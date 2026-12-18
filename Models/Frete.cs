using System.ComponentModel.DataAnnotations;

namespace ObraCircular.Models;

public class Frete
{
    public int Id { get; set; }
    public int AnuncioId { get; set; }
    public Anuncio? Anuncio { get; set; }
    public int SolicitanteId { get; set; }
    public int? TransportadorId { get; set; }
    public Transportador? Transportador { get; set; }
    [Required, MaxLength(180)] public string Origem { get; set; } = "";
    [Required, MaxLength(180)] public string Destino { get; set; } = "";
    [Range(0, 1000000)] public decimal? Valor { get; set; }
    public StatusFrete Status { get; set; } = StatusFrete.Solicitado;
    public DateTime? DataColeta { get; set; }
    public DateTime? DataEntrega { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public ICollection<Entrega> Entregas { get; set; } = new List<Entrega>();
}

