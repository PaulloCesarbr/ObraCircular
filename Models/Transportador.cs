using System.ComponentModel.DataAnnotations;

namespace ObraCircular.Models;

public class Transportador
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    [Required, MaxLength(100)] public string NomeEmpresa { get; set; } = "";
    [Required, MaxLength(60)] public string TipoVeiculo { get; set; } = "";
    [Range(1, 100000)] public decimal CapacidadeKg { get; set; }
    [MaxLength(180)] public string AreaAtendimento { get; set; } = "";
    public bool Ativo { get; set; } = true;
}
