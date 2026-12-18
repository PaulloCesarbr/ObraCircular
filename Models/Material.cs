using System.ComponentModel.DataAnnotations;

namespace ObraCircular.Models;

public class Material
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Nome { get; set; } = "";
    [Required, MaxLength(80)] public string Categoria { get; set; } = "";
    [MaxLength(500)] public string? Descricao { get; set; }
    public bool AceitaReutilizacao { get; set; } = true;
}
