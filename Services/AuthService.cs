using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ObraCircular.Data;
using ObraCircular.DTOs;
using ObraCircular.Models;

namespace ObraCircular.Services;

public class AuthService(ApplicationDbContext db, IConfiguration config)
{
    private readonly PasswordHasher<Usuario> _hasher = new();
    public async Task<(Usuario? User, string? Error)> Register(RegistrarDto dto)
    {
        if (!Enum.TryParse<PerfilUsuario>(dto.Perfil, true, out var perfil))
            return (null, "Perfil inválido.");
        if (await db.Usuarios.AnyAsync(x => x.Email == dto.Email))
            return (null, "E-mail já cadastrado.");
        var user = new Usuario { Nome = dto.Nome.Trim(), Email = dto.Email.Trim().ToLowerInvariant(),
            Perfil = perfil.ToString(), Telefone = dto.Telefone, Cidade = dto.Cidade };
        user.SenhaHash = _hasher.HashPassword(user, dto.Senha);
        db.Usuarios.Add(user);
        await db.SaveChangesAsync();
        return (user, null);
    }
    public async Task<(TokenDto? Token, string? Error)> Login(LoginDto dto)
    {
        var user = await db.Usuarios.SingleOrDefaultAsync(x => x.Email == dto.Email.ToLower());
        if (user is null || _hasher.VerifyHashedPassword(user, user.SenhaHash, dto.Senha) == PasswordVerificationResult.Failed)
            return (null, "Credenciais inválidas.");
        var expires = DateTime.UtcNow.AddHours(4);
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Nome), new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Perfil) };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(config["Jwt:Issuer"], config["Jwt:Audience"],
            claims, expires: expires, signingCredentials: credentials);
        return (new TokenDto(new JwtSecurityTokenHandler().WriteToken(token), expires, user.Nome, user.Perfil), null);
    }
}
