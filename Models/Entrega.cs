using System.ComponentModel.DataAnnotations;

namespace ObraCircular.Models;

public class Entrega
{
    public int Id { get; set; }
    public int FreteId { get; set; }
    public Frete? Frete { get; set; }
    [Required, MaxLength(40)] public string Status { get; set; } = "Frete solicitado";
    [MaxLength(500)] public string? Observacao { get; set; }
    public DateTime RegistradoEm { get; set; } = DateTime.UtcNow;
}
