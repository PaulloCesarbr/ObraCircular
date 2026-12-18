using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ObraCircular.Models;

public class Anuncio
{
    public int Id { get; set; }
    [Required, MaxLength(120)] public string Titulo { get; set; } = "";
    [MaxLength(1000)] public string? Descricao { get; set; }
    [Range(0, 100000000)] public decimal Preco { get; set; }
    [Range(0.01, 100000)] public decimal Quantidade { get; set; }
    [Required, MaxLength(20)] public string Unidade { get; set; } = "un";
    [Required, MaxLength(180)] public string Cidade { get; set; } = "";
    [MaxLength(180)] public string Estado { get; set; } = "BA";
    [MaxLength(500)] public string? FotoUrl { get; set; }
    public CondicaoMaterial Condicao { get; set; } = CondicaoMaterial.Reutilizavel;
    public StatusAnuncio Status { get; set; } = StatusAnuncio.Ativo;
    public int MaterialId { get; set; }
    public Material? Material { get; set; }
    public int VendedorId { get; set; }
    public Usuario? Vendedor { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
