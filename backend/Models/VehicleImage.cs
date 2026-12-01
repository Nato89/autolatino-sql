using System.ComponentModel.DataAnnotations.Schema;

namespace AutoLatino.Backend.Models;

public sealed class VehicleImage
{
    [Column("id")]
    public int Id { get; set; }

    [Column("vehicle_id")]
    public string VehicleId { get; set; } = string.Empty;

    [Column("url")]
    public string Url { get; set; } = string.Empty;

    [Column("posicion")]
    public int Posicion { get; set; }

    public Vehicle Vehicle { get; set; } = null!;
}
