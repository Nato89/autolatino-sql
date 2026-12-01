using System.ComponentModel.DataAnnotations.Schema;

namespace AutoLatino.Backend.Models;

public sealed class CreditApplication
{
    [Column("id")]
    public string Id { get; set; } = string.Empty;

    [Column("nombres")]
    public string Nombres { get; set; } = string.Empty;

    [Column("cedula")]
    public string Cedula { get; set; } = string.Empty;

    [Column("celular")]
    public string Celular { get; set; } = string.Empty;

    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Column("ocupacion")]
    public string Ocupacion { get; set; } = string.Empty;

    [Column("ingresos")]
    public string Ingresos { get; set; } = string.Empty;

    [Column("refPersonalNombre")]
    public string RefPersonalNombre { get; set; } = string.Empty;

    [Column("refPersonalTel")]
    public string RefPersonalTel { get; set; } = string.Empty;

    [Column("refFamiliarNombre")]
    public string RefFamiliarNombre { get; set; } = string.Empty;

    [Column("refFamiliarTel")]
    public string RefFamiliarTel { get; set; } = string.Empty;

    [Column("estado")]
    public string Estado { get; set; } = string.Empty;

    [Column("razonNegacion")]
    public string? RazonNegacion { get; set; }

    [Column("createdAt")]
    public DateTime CreatedAt { get; set; }

    [Column("updatedAt")]
    public DateTime UpdatedAt { get; set; }

    public ICollection<CreditApplicationFile> Files { get; set; } = new List<CreditApplicationFile>();
}
