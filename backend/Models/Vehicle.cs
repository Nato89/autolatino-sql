using System.ComponentModel.DataAnnotations.Schema;

namespace AutoLatino.Backend.Models;

public sealed class Vehicle
{
    [Column("id")]
    public string Id { get; set; } = string.Empty;

    [Column("brand")]
    public string Brand { get; set; } = string.Empty;

    [Column("model")]
    public string Model { get; set; } = string.Empty;

    [Column("year")]
    public int Year { get; set; }

    [Column("price", TypeName = "numeric(14,2)")]
    public decimal Price { get; set; }

    [Column("km")]
    public int Km { get; set; }

    [Column("transmission")]
    public string Transmission { get; set; } = string.Empty;

    [Column("features")]
    public string? Features { get; set; }

    public ICollection<VehicleImage> Images { get; set; } = new List<VehicleImage>();
}
