using System.ComponentModel.DataAnnotations;

namespace ObraCircular.Models;

public class Negociacao
{
    public int Id { get; set; }
    public int AnuncioId { get; set; }
    public Anuncio? Anuncio { get; set; }
    public int CompradorId { get; set; }
    public Usuario? Comprador { get; set; }
    public TipoNegociacao Tipo { get; set; } = TipoNegociacao.Compra;
    public StatusNegociacao Status { get; set; } = StatusNegociacao.Solicitada;
    [Range(0.01, 100000)] public decimal Quantidade { get; set; }
    [MaxLength(500)] public string? Observacao { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
