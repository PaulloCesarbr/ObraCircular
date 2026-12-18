using System.ComponentModel.DataAnnotations;

namespace ObraCircular.Models;

public class Usuario
{
    public int Id { get; set; }
    [Required, MaxLength(120)] public string Nome { get; set; } = "";
    [Required, EmailAddress, MaxLength(180)] public string Email { get; set; } = "";
    [Required] public string SenhaHash { get; set; } = "";
    [Required, MaxLength(20)] public string Perfil { get; set; } = nameof(PerfilUsuario.Comprador);
    [MaxLength(30)] public string? Telefone { get; set; }
    [MaxLength(180)] public string? Cidade { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public ICollection<Anuncio> Anuncios { get; set; } = new List<Anuncio>();
}
