using AutoLatino.Backend.Contracts;
using AutoLatino.Backend.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AutoLatino.Backend.Endpoints;

public static class VehicleEndpoints
{
    public static WebApplication MapVehicleEndpoints(this WebApplication app)
    {
        app.MapGet("/api/vehicles", async (
                IVehicleService service,
                CancellationToken cancellationToken) =>
                TypedResults.Ok(await service.GetAllAsync(cancellationToken)))
            .WithName("GetVehicles")
            .WithSummary("List vehicles")
            .WithDescription("Returns vehicles with image URLs ordered by their position.");

        app.MapGet("/api/vehicles/{id}", async Task<Results<Ok<VehicleResponse>, NotFound>> (
                string id,
                IVehicleService service,
                CancellationToken cancellationToken) =>
            {
                var vehicle = await service.GetByIdAsync(id, cancellationToken);
                return vehicle is null ? TypedResults.NotFound() : TypedResults.Ok(vehicle);
            })
            .WithName("GetVehicleById")
            .WithSummary("Get a vehicle")
            .WithDescription("Returns a vehicle and its ordered image URLs.");

        app.MapPost("/api/vehicles", async Task<Results<Created<VehicleResponse>, ValidationProblem>> (
                CreateVehicleRequest request,
                IVehicleService service,
                CancellationToken cancellationToken) =>
            {
                var errors = VehicleValidation.Validate(request);
                if (errors.Count > 0)
                    return TypedResults.ValidationProblem(errors);

                var vehicle = await service.CreateAsync(request, cancellationToken);
                return TypedResults.Created($"/api/vehicles/{vehicle.Id}", vehicle);
            })
            .RequireAuthorization("FirebaseAdmin")
            .WithName("CreateVehicle")
            .WithSummary("Create a vehicle")
            .WithDescription("Creates a vehicle and stores between one and five ordered image URLs.");

        app.MapPut("/api/vehicles/{id}", async Task<Results<Ok<VehicleResponse>, NotFound, ValidationProblem>> (
                string id,
                UpdateVehicleRequest request,
                IVehicleService service,
                CancellationToken cancellationToken) =>
            {
                var errors = VehicleValidation.Validate(request);
                if (errors.Count > 0)
                    return TypedResults.ValidationProblem(errors);

                var vehicle = await service.UpdateAsync(id, request, cancellationToken);
                return vehicle is null ? TypedResults.NotFound() : TypedResults.Ok(vehicle);
            })
            .RequireAuthorization("FirebaseAdmin")
            .WithName("UpdateVehicle")
            .WithSummary("Update a vehicle")
            .WithDescription("Updates vehicle data and replaces its images when an images array is supplied.");

        app.MapDelete("/api/vehicles/{id}", async Task<Results<NoContent, NotFound>> (
                string id,
                IVehicleService service,
                CancellationToken cancellationToken) =>
            {
                var deleted = await service.DeleteAsync(id, cancellationToken);
                return deleted ? TypedResults.NoContent() : TypedResults.NotFound();
            })
            .RequireAuthorization("FirebaseAdmin")
            .WithName("DeleteVehicle")
            .WithSummary("Delete a vehicle")
            .WithDescription("Deletes a vehicle; related image rows are deleted by the database cascade.");

        return app;
    }

    private static class VehicleValidation
    {
        public static Dictionary<string, string[]> Validate(CreateVehicleRequest request)
        {
            var errors = ValidateFields(
                request.Brand,
                request.Model,
                request.Transmission,
                request.Images);

            if (request.Images is null || request.Images.Length is < 1 or > 5)
                errors["images"] = ["A vehicle must have between one and five images."];

            return errors;
        }

        public static Dictionary<string, string[]> Validate(UpdateVehicleRequest request)
        {
            var errors = ValidateFields(
                request.Brand,
                request.Model,
                request.Transmission,
                request.Images);

            if (request.Images is not null && request.Images.Length is < 1 or > 5)
                errors["images"] = ["When supplied, images must contain between one and five URLs."];

            return errors;
        }

        private static Dictionary<string, string[]> ValidateFields(
            string? brand,
            string? model,
            string? transmission,
            string[]? images)
        {
            var errors = new Dictionary<string, string[]>();

            if (string.IsNullOrWhiteSpace(brand))
                errors["brand"] = ["Brand is required."];
            if (string.IsNullOrWhiteSpace(model))
                errors["model"] = ["Model is required."];
            if (string.IsNullOrWhiteSpace(transmission))
                errors["transmission"] = ["Transmission is required."];
            if (images is not null && images.Any(string.IsNullOrWhiteSpace))
                errors["images"] = ["Image URLs cannot be empty."];
            if (images is not null && images.Any(image =>
                    !CloudinaryAssetPolicy.TryResolvePublicId(image, "image", false, out var publicId)
                    || !publicId.StartsWith("autolatino-sql/vehiculos/", StringComparison.Ordinal)))
            {
                errors["images"] = ["Vehicle images must be stored under autolatino-sql/vehiculos."];
            }

            return errors;
        }
    }
}
