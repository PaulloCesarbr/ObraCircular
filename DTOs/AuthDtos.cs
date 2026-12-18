using System.ComponentModel.DataAnnotations;

namespace ObraCircular.DTOs;

public record RegistrarDto([Required, MaxLength(120)] string Nome,
    [Required, EmailAddress] string Email, [Required, MinLength(8)] string Senha,
    [Required] string Perfil, string? Telefone, string? Cidade);
public record LoginDto([Required, EmailAddress] string Email, [Required] string Senha);
public record TokenDto(string Token, DateTime ExpiraEm, string Nome, string Perfil);
