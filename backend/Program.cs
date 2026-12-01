using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using AutoLatino.Backend.Contracts;
using AutoLatino.Backend.Data;
using AutoLatino.Backend.Endpoints;
using AutoLatino.Backend.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IO;

var envDirectory = Directory.GetCurrentDirectory();
var envFilePath = Path.GetFullPath(Path.Combine(envDirectory, ".env"));
if (!File.Exists(envFilePath))
{
    envFilePath = Path.GetFullPath(Path.Combine(envDirectory, "..", ".env"));
}
if (File.Exists(envFilePath))
{
    DotNetEnv.Env.NoClobber().Load(envFilePath);
}

var builder = WebApplication.CreateBuilder(args);

var firebaseProjectId = builder.Configuration["FIREBASE_PROJECT_ID"]
    ?? builder.Configuration["VITE_FIREBASE_PROJECT_ID"]
    ?? builder.Configuration["Firebase:ProjectId"];
if (string.IsNullOrWhiteSpace(firebaseProjectId))
{
    throw new InvalidOperationException(
        "Configure VITE_FIREBASE_PROJECT_ID or FIREBASE_PROJECT_ID for Firebase token validation.");
}

var firebaseIssuer = $"https://securetoken.google.com/{firebaseProjectId}";
var firebaseAdminUids = (builder.Configuration["FIREBASE_ADMIN_UIDS"] ?? string.Empty)
    .Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .ToHashSet(StringComparer.Ordinal);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = firebaseIssuer;
        options.Audience = firebaseProjectId;
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = firebaseIssuer,
            ValidateAudience = true,
            ValidAudience = firebaseProjectId,
            ValidateLifetime = true,
            NameClaimType = "sub"
        };
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("FirebaseAdmin", policy =>
        policy.RequireAuthenticatedUser()
            .RequireAssertion(context =>
            {
                var uid = context.User.FindFirst("sub")?.Value;
                return uid is not null && firebaseAdminUids.Contains(uid);
            }));
});

var databaseUrl = builder.Configuration["DATABASE_URL"]
    ?? builder.Configuration.GetConnectionString("DefaultConnection");
var databaseConnectionString = string.IsNullOrWhiteSpace(databaseUrl)
    ? null
    : NeonConnectionString.Resolve(databaseUrl);
var hasDatabaseConnection = databaseConnectionString is not null;
if (databaseConnectionString is not null)
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(databaseConnectionString));
    builder.Services.AddScoped<IVehicleService, VehicleService>();
    builder.Services.AddScoped<IContactService, ContactService>();
    builder.Services.AddScoped<ICreditApplicationService, CreditApplicationService>();
}

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddHttpClient();

// 1. CONFIGURACIÓN DE CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
            "http://localhost:5173", 
            "http://localhost:3000", 
            "https://autolatino-sql.web.app",
            "https://autolatino-sql.firebaseapp.com"
        )
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 2. CONFIGURACIÓN DE CLOUDINARY
builder.Services.AddSingleton<Cloudinary>(sp =>
{
    var config = builder.Configuration.GetSection("CloudinarySettings");
    var cloudName = config["CloudName"];
    var apiKey = config["ApiKey"];
    var apiSecret = config["ApiSecret"];

    var account = new Account(cloudName, apiKey, apiSecret);
    return new Cloudinary(account);
});

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (hasDatabaseConnection)
{
    app.MapGet("/api/health/database", async (AppDbContext db, CancellationToken cancellationToken) =>
    {
        var result = await db.Database
            .SqlQueryRaw<int>("SELECT 1 AS \"Value\"")
            .SingleAsync(cancellationToken);

        return Results.Ok(new { status = "connected", result });
    });
}
else
{
    app.MapGet("/api/health/database", () =>
        Results.Problem("Database connection is not configured.", statusCode: StatusCodes.Status503ServiceUnavailable));
}

if (hasDatabaseConnection)
{
    app.MapVehicleEndpoints();
    app.MapContactEndpoints();
    app.MapCreditApplicationEndpoints();
}
else
{
    static IResult DatabaseUnavailable() =>
        TypedResults.Problem(
            title: "Database unavailable",
            detail: "Database connection is not configured.",
            statusCode: StatusCodes.Status503ServiceUnavailable);

    app.MapGet("/api/vehicles", DatabaseUnavailable);
    app.MapGet("/api/vehicles/{id}", DatabaseUnavailable);
    app.MapPost("/api/vehicles", DatabaseUnavailable);
    app.MapPut("/api/vehicles/{id}", DatabaseUnavailable);
    app.MapDelete("/api/vehicles/{id}", DatabaseUnavailable);
    app.MapGet("/api/contacts", DatabaseUnavailable);
    app.MapGet("/api/contacts/{id}", DatabaseUnavailable);
    app.MapPost("/api/contacts", DatabaseUnavailable);
    app.MapDelete("/api/contacts/{id}", DatabaseUnavailable);
    app.MapGet("/api/credit-applications", DatabaseUnavailable);
    app.MapGet("/api/credit-applications/{id}", DatabaseUnavailable);
    app.MapGet("/api/credit-applications/status", DatabaseUnavailable);
    app.MapPost("/api/credit-applications", DatabaseUnavailable);
    app.MapPut("/api/credit-applications/{id}", DatabaseUnavailable);
    app.MapDelete("/api/credit-applications/{id}", DatabaseUnavailable);
}

app.MapPost("/api/upload/cedula", async Task<IResult> (
    IFormFile? file,
    Cloudinary cloudinary,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    if (file is null || file.Length == 0)
        return TypedResults.BadRequest("No se envió ningún archivo.");

    var extension = Path.GetExtension(file.FileName);
    var isPdf = extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase);
    var isImage = extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase)
        || extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)
        || extension.Equals(".png", StringComparison.OrdinalIgnoreCase);
    if (!isPdf && !isImage)
        return TypedResults.BadRequest("Solo se permiten archivos JPG, PNG o PDF.");

    using var stream = file.OpenReadStream();
    UploadResult uploadResult;
    if (isPdf)
    {
        uploadResult = await cloudinary.UploadAsync(new RawUploadParams
        {
            File = new FileDescription(file.FileName, stream),
            Type = "private",
            Folder = "autolatino-sql/creditos"
        }, null, cancellationToken);
    }
    else
    {
        uploadResult = await cloudinary.UploadAsync(new ImageUploadParams
        {
            File = new FileDescription(file.FileName, stream),
            Type = "private",
            Folder = "autolatino-sql/creditos"
        }, cancellationToken);
    }

    if (uploadResult.Error is not null)
    {
        logger.LogError("Cloudinary credit file upload failed: {Error}", uploadResult.Error.Message);
        return TypedResults.Problem(
            title: "File upload failed",
            detail: "Cloudinary could not store the credit application file.",
            statusCode: StatusCodes.Status502BadGateway);
    }

    return TypedResults.Ok(new
    {
        publicId = uploadResult.PublicId,
        resourceType = isPdf ? "raw" : "image"
    });
})
.DisableAntiforgery();

app.MapGet("/api/cedula-url", IResult (
    string publicId,
    string resourceType,
    Cloudinary cloudinary) =>
{
    if (!CloudinaryAssetPolicy.TryResolvePublicId(publicId, resourceType, true, out var scopedPublicId)
        || !scopedPublicId.StartsWith("autolatino-sql/creditos/", StringComparison.Ordinal))
    {
        return TypedResults.BadRequest("El identificador del archivo no es válido.");
    }

    var signedUrl = CloudinaryAssetPolicy.BuildPrivateUrl(cloudinary, scopedPublicId, resourceType);
    return TypedResults.Ok(new { url = signedUrl });
})
.RequireAuthorization("FirebaseAdmin");

app.MapGet("/api/download", async Task<IResult> (
    string publicId,
    string resourceType,
    Cloudinary cloudinary,
    IHttpClientFactory httpClientFactory,
    CancellationToken cancellationToken) =>
{
    if (!CloudinaryAssetPolicy.TryResolvePublicId(publicId, resourceType, true, out var scopedPublicId)
        || !scopedPublicId.StartsWith("autolatino-sql/creditos/", StringComparison.Ordinal))
    {
        return TypedResults.BadRequest("El identificador del archivo no es válido.");
    }

    var signedUrl = CloudinaryAssetPolicy.BuildPrivateUrl(cloudinary, scopedPublicId, resourceType);
    using var response = await httpClientFactory.CreateClient().GetAsync(signedUrl, cancellationToken);
    if (!response.IsSuccessStatusCode)
        return TypedResults.NotFound();

    var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
    var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";
    var fileName = Path.GetFileName(scopedPublicId);
    if (Path.GetExtension(fileName).Length == 0)
    {
        fileName += resourceType == "raw"
            ? ".pdf"
            : contentType.Contains("png", StringComparison.OrdinalIgnoreCase)
                ? ".png"
                : ".jpg";
    }

    return TypedResults.File(
        bytes,
        contentType,
        fileDownloadName: fileName);
})
.RequireAuthorization("FirebaseAdmin");

app.MapPost("/api/delete", async Task<IResult> (
    DeleteCloudinaryAssetRequest request,
    Cloudinary cloudinary,
    ILogger<Program> logger) =>
{
    if (!CloudinaryAssetPolicy.TryResolvePublicId(
            request.PublicId,
            request.ResourceType,
            request.IsPrivate,
            out var scopedPublicId))
    {
        return TypedResults.BadRequest("Solo se permiten archivos de autolatino-sql.");
    }

    var deletionParams = new DeletionParams(scopedPublicId)
    {
        ResourceType = request.ResourceType == "raw"
            ? CloudinaryDotNet.Actions.ResourceType.Raw
            : CloudinaryDotNet.Actions.ResourceType.Image,
        Type = request.IsPrivate ? "private" : "upload"
    };
    var deletionResult = await cloudinary.DestroyAsync(deletionParams);
    if (deletionResult.Result == "ok")
        return TypedResults.Ok(new { message = "Archivo eliminado." });
    if (deletionResult.Result == "not found")
        return TypedResults.NoContent();

    logger.LogError(
        "Cloudinary asset deletion failed for an app-owned asset: {Error}",
        deletionResult.Error?.Message);
    return TypedResults.Problem(
        title: "File deletion failed",
        detail: "Cloudinary could not delete the file.",
        statusCode: StatusCodes.Status502BadGateway);
})
.RequireAuthorization("FirebaseAdmin");

app.MapPost("/api/upload/vehiculo", async Task<IResult> (
    IFormFile? file,
    Cloudinary cloudinary,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    if (file is null || file.Length == 0)
        return TypedResults.BadRequest("No se envió ninguna imagen.");

    var extension = Path.GetExtension(file.FileName);
    if (!extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase)
        && !extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)
        && !extension.Equals(".png", StringComparison.OrdinalIgnoreCase))
    {
        return TypedResults.BadRequest("Solo se permiten imágenes JPG o PNG para vehículos.");
    }

    using var stream = file.OpenReadStream();
    var uploadResult = await cloudinary.UploadAsync(new ImageUploadParams
    {
        File = new FileDescription(file.FileName, stream),
        Folder = "autolatino-sql/vehiculos",
        Type = "upload"
    }, cancellationToken);

    if (uploadResult.Error is not null || uploadResult.SecureUrl is null)
    {
        logger.LogError("Cloudinary vehicle image upload failed: {Error}", uploadResult.Error?.Message);
        return TypedResults.Problem(
            title: "Image upload failed",
            detail: "Cloudinary could not store the vehicle image.",
            statusCode: StatusCodes.Status502BadGateway);
    }

    return TypedResults.Ok(new { secure_url = uploadResult.SecureUrl.ToString() });
})
.RequireAuthorization("FirebaseAdmin")
.DisableAntiforgery();

app.Run();
