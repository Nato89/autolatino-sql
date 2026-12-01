using System.ComponentModel.DataAnnotations.Schema;

namespace AutoLatino.Backend.Models;

public sealed class Contact
{
    [Column("id")]
    public string Id { get; set; } = string.Empty;

    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Column("celular")]
    public string Celular { get; set; } = string.Empty;

    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Column("asunto")]
    public string Asunto { get; set; } = string.Empty;

    [Column("mensaje")]
    public string Mensaje { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}
