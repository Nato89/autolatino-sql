using AutoLatino.Backend.Contracts;
using AutoLatino.Backend.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AutoLatino.Backend.Endpoints;

public static class ContactEndpoints
{
    public static WebApplication MapContactEndpoints(this WebApplication app)
    {
        app.MapGet("/api/contacts", async (
                IContactService service,
                CancellationToken cancellationToken) =>
                TypedResults.Ok(await service.GetAllAsync(cancellationToken)))
            .RequireAuthorization("FirebaseAdmin")
            .WithName("GetContacts")
            .WithSummary("List contacts")
            .WithDescription("Returns contact messages ordered from newest to oldest.");

        app.MapGet("/api/contacts/{id}", async Task<Results<Ok<ContactResponse>, NotFound>> (
                string id,
                IContactService service,
                CancellationToken cancellationToken) =>
            {
                var contact = await service.GetByIdAsync(id, cancellationToken);
                return contact is null ? TypedResults.NotFound() : TypedResults.Ok(contact);
            })
            .RequireAuthorization("FirebaseAdmin")
            .WithName("GetContactById")
            .WithSummary("Get a contact")
            .WithDescription("Returns a contact message by its ID.");

        app.MapPost("/api/contacts", async Task<Results<Created<ContactResponse>, ValidationProblem>> (
                CreateContactRequest request,
                IContactService service,
                CancellationToken cancellationToken) =>
            {
                var errors = Validate(request);
                if (errors.Count > 0)
                    return TypedResults.ValidationProblem(errors);

                var contact = await service.CreateAsync(request, cancellationToken);
                return TypedResults.Created($"/api/contacts/{contact.Id}", contact);
            })
            .WithName("CreateContact")
            .WithSummary("Create a contact")
            .WithDescription("Stores a contact message and returns the created record.");

        app.MapDelete("/api/contacts/{id}", async Task<Results<NoContent, NotFound>> (
                string id,
                IContactService service,
                CancellationToken cancellationToken) =>
            {
                var deleted = await service.DeleteAsync(id, cancellationToken);
                return deleted ? TypedResults.NoContent() : TypedResults.NotFound();
            })
            .RequireAuthorization("FirebaseAdmin")
            .WithName("DeleteContact")
            .WithSummary("Delete a contact")
            .WithDescription("Deletes a contact message by ID.");

        return app;
    }

    private static Dictionary<string, string[]> Validate(CreateContactRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(request.Nombre))
            errors["nombre"] = ["Name is required."];
        if (string.IsNullOrWhiteSpace(request.Celular))
            errors["celular"] = ["Mobile number is required."];
        if (string.IsNullOrWhiteSpace(request.Email))
            errors["email"] = ["Email is required."];
        if (string.IsNullOrWhiteSpace(request.Asunto))
            errors["asunto"] = ["Subject is required."];
        return errors;
    }

}
