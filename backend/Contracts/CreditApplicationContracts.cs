namespace AutoLatino.Backend.Contracts;

/// <summary>Cloudinary file reference included with a credit application.</summary>
public sealed record CreateCreditApplicationFileRequest
{
    public required string PublicId { get; init; }
    public required string ResourceType { get; init; }
}

/// <summary>Payload for creating a credit application and its private file references.</summary>
public sealed record CreateCreditApplicationRequest
{
    public required string Nombres { get; init; }
    public required string Cedula { get; init; }
    public required string Celular { get; init; }
    public required string Email { get; init; }
    public required string Ocupacion { get; init; }
    public required string Ingresos { get; init; }
    public required string RefPersonalNombre { get; init; }
    public required string RefPersonalTel { get; init; }
    public required string RefFamiliarNombre { get; init; }
    public required string RefFamiliarTel { get; init; }
    public CreateCreditApplicationFileRequest[]? Archivos { get; init; }
}

/// <summary>Cloudinary file reference returned with a credit application.</summary>
public sealed record CreditApplicationFileResponse(
    string PublicId,
    string ResourceType);

/// <summary>Payload for changing a credit application's review status.</summary>
public sealed record UpdateCreditApplicationRequest
{
    public required string Estado { get; init; }
    public string? RazonNegacion { get; init; }
}

/// <summary>Minimal credit application status exposed to the applicant.</summary>
public sealed record CreditApplicationStatusResponse(
    string Nombres,
    string Estado,
    string? RazonNegacion);

/// <summary>Credit application returned by the API, including its private Cloudinary file references.</summary>
public sealed record CreditApplicationResponse(
    string Id,
    string Nombres,
    string Cedula,
    string Celular,
    string Email,
    string Ocupacion,
    string Ingresos,
    string RefPersonalNombre,
    string RefPersonalTel,
    string RefFamiliarNombre,
    string RefFamiliarTel,
    string Estado,
    string? RazonNegacion,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    CreditApplicationFileResponse[] Archivos);
