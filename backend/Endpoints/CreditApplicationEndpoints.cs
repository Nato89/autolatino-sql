using AutoLatino.Backend.Contracts;
using AutoLatino.Backend.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AutoLatino.Backend.Endpoints;

public static class CreditApplicationEndpoints
{
    public static WebApplication MapCreditApplicationEndpoints(this WebApplication app)
    {
        app.MapGet("/api/credit-applications", async (
                ICreditApplicationService service,
                CancellationToken cancellationToken) =>
                TypedResults.Ok(await service.GetAllAsync(cancellationToken)))
            .RequireAuthorization("FirebaseAdmin")
            .WithName("GetCreditApplications")
            .WithSummary("List credit applications")
            .WithDescription("Returns credit applications with their Cloudinary file IDs ordered by position.");

        app.MapGet("/api/credit-applications/{id}", async Task<Results<Ok<CreditApplicationResponse>, NotFound>> (
                string id,
                ICreditApplicationService service,
                CancellationToken cancellationToken) =>
            {
                var application = await service.GetByIdAsync(id, cancellationToken);
                return application is null
                    ? TypedResults.NotFound()
                    : TypedResults.Ok(application);
            })
            .RequireAuthorization("FirebaseAdmin")
            .WithName("GetCreditApplicationById")
            .WithSummary("Get a credit application")
            .WithDescription("Returns one credit application and its ordered Cloudinary file IDs.");

        app.MapGet("/api/credit-applications/status", async Task<Results<Ok<CreditApplicationStatusResponse>, BadRequest<string>, NotFound>> (
                string cedula,
                ICreditApplicationService service,
                CancellationToken cancellationToken) =>
            {
                var normalizedCedula = cedula.Trim();
                if (string.IsNullOrWhiteSpace(normalizedCedula))
                    return TypedResults.BadRequest("La cédula es obligatoria.");

                var status = await service.GetStatusByCedulaAsync(normalizedCedula, cancellationToken);
                return status is null ? TypedResults.NotFound() : TypedResults.Ok(status);
            })
            .WithName("GetCreditApplicationStatus")
            .WithSummary("Look up an application status")
            .WithDescription("Returns only the status and applicant name for the supplied ID number.");

        app.MapPost("/api/credit-applications", async Task<Results<Created<CreditApplicationResponse>, ValidationProblem>> (
                CreateCreditApplicationRequest request,
                ICreditApplicationService service,
                CancellationToken cancellationToken) =>
            {
                var errors = Validate(request);
                if (errors.Count > 0)
                    return TypedResults.ValidationProblem(errors);

                var application = await service.CreateAsync(request, cancellationToken);
                return TypedResults.Created(
                    $"/api/credit-applications/{application.Id}",
                    application);
            })
            .WithName("CreateCreditApplication")
            .WithSummary("Create a credit application")
            .WithDescription("Stores application data and one or two Cloudinary file references.");

        app.MapPut("/api/credit-applications/{id}", async Task<Results<Ok<CreditApplicationResponse>, NotFound, ValidationProblem>> (
                string id,
                UpdateCreditApplicationRequest request,
                ICreditApplicationService service,
                CancellationToken cancellationToken) =>
            {
                var errors = Validate(request);
                if (errors.Count > 0)
                    return TypedResults.ValidationProblem(errors);

                var application = await service.UpdateAsync(id, request, cancellationToken);
                return application is null
                    ? TypedResults.NotFound()
                    : TypedResults.Ok(application);
            })
            .RequireAuthorization("FirebaseAdmin")
            .WithName("UpdateCreditApplication")
            .WithSummary("Update a credit application status")
            .WithDescription("Updates the review status and rejection reason of an application.");

        app.MapDelete("/api/credit-applications/{id}", async Task<Results<NoContent, NotFound>> (
                string id,
                ICreditApplicationService service,
                CancellationToken cancellationToken) =>
            {
                var deleted = await service.DeleteAsync(id, cancellationToken);
                return deleted ? TypedResults.NoContent() : TypedResults.NotFound();
            })
            .RequireAuthorization("FirebaseAdmin")
            .WithName("DeleteCreditApplication")
            .WithSummary("Delete a credit application")
            .WithDescription("Deletes an application and its related file records.");

        return app;
    }

    private static Dictionary<string, string[]> Validate(UpdateCreditApplicationRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        if (request.Estado is not ("Inicial" or "En estudio" or "Aprobado" or "Negado"))
            errors["estado"] = ["El estado no es válido."];

        if (request.Estado == "Negado" && string.IsNullOrWhiteSpace(request.RazonNegacion))
            errors["razonNegacion"] = ["La razón es obligatoria cuando se niega una solicitud."];

        return errors;
    }

    private static Dictionary<string, string[]> Validate(CreateCreditApplicationRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        AddRequiredError(errors, "nombres", request.Nombres);
        AddRequiredError(errors, "cedula", request.Cedula);
        AddRequiredError(errors, "celular", request.Celular);
        AddRequiredError(errors, "email", request.Email);
        AddRequiredError(errors, "ocupacion", request.Ocupacion);
        AddRequiredError(errors, "ingresos", request.Ingresos);
        AddRequiredError(errors, "refPersonalNombre", request.RefPersonalNombre);
        AddRequiredError(errors, "refPersonalTel", request.RefPersonalTel);
        AddRequiredError(errors, "refFamiliarNombre", request.RefFamiliarNombre);
        AddRequiredError(errors, "refFamiliarTel", request.RefFamiliarTel);

        if (request.Archivos is null || request.Archivos.Length is < 1 or > 2)
        {
            errors["archivos"] = ["A credit application must have one or two files."];
        }
        else
        {
            for (var index = 0; index < request.Archivos.Length; index++)
            {
                var file = request.Archivos[index];
                if (file is null)
                {
                    errors[$"archivos[{index}]"] = ["File metadata is required."];
                    continue;
                }

                if (string.IsNullOrWhiteSpace(file.PublicId))
                    errors[$"archivos[{index}].publicId"] = ["PublicId is required."];

                if (file.ResourceType is not ("image" or "raw"))
                    errors[$"archivos[{index}].resourceType"] = ["Resource type must be 'image' or 'raw'."];
                else if (!string.IsNullOrWhiteSpace(file.PublicId)
                    && !CloudinaryAssetPolicy.TryResolvePublicId(
                        file.PublicId,
                        file.ResourceType,
                        true,
                        out _))
                {
                    errors[$"archivos[{index}].publicId"] = ["Credit files must be stored under autolatino-sql/creditos."];
                }
            }
        }

        return errors;
    }

    private static void AddRequiredError(
        IDictionary<string, string[]> errors,
        string field,
        string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            errors[field] = [$"{field} is required."];
    }
}
