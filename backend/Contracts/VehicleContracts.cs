namespace AutoLatino.Backend.Contracts;

/// <summary>Payload for creating a vehicle with its image URLs.</summary>
public sealed record CreateVehicleRequest
{
    public required string Brand { get; init; }
    public required string Model { get; init; }
    public required int Year { get; init; }
    public required decimal Price { get; init; }
    public required int Km { get; init; }
    public required string Transmission { get; init; }
    public string? Features { get; init; }
    public required string[] Images { get; init; }
}

/// <summary>Payload for replacing a vehicle's data and optionally its image URLs.</summary>
public sealed record UpdateVehicleRequest
{
    public required string Brand { get; init; }
    public required string Model { get; init; }
    public required int Year { get; init; }
    public required decimal Price { get; init; }
    public required int Km { get; init; }
    public required string Transmission { get; init; }
    public string? Features { get; init; }
    public string[]? Images { get; init; }
}

/// <summary>Vehicle data returned by the API, with image URLs ordered by position.</summary>
public sealed record VehicleResponse(
    string Id,
    string Brand,
    string Model,
    int Year,
    decimal Price,
    int Km,
    string Transmission,
    string? Features,
    string[] Images);
