using System.ComponentModel.DataAnnotations.Schema;

namespace AutoLatino.Backend.Models;

public sealed class CreditApplicationFile
{
    [Column("id")]
    public int Id { get; set; }

    [Column("credit_application_id")]
    public string CreditApplicationId { get; set; } = string.Empty;

    [Column("archivos")]
    public string Archivos { get; set; } = string.Empty;

    [Column("resourceType")]
    public string ResourceType { get; set; } = string.Empty;

    [Column("position")]
    public int Position { get; set; }

    public CreditApplication CreditApplication { get; set; } = null!;
}
