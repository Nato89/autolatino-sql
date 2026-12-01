namespace AutoLatino.Backend.Contracts;

/// <summary>Payload for creating a contact message.</summary>
public sealed record CreateContactRequest
{
    public required string Nombre { get; init; }
    public required string Celular { get; init; }
    public required string Email { get; init; }
    public required string Asunto { get; init; }
    public required string Mensaje { get; init; }
}

/// <summary>Contact message data returned by the API.</summary>
public sealed record ContactResponse(
    string Id,
    string Nombre,
    string Celular,
    string Email,
    string Asunto,
    string Mensaje,
    DateTimeOffset CreatedAt);
