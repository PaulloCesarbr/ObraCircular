using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ObraCircular.Data;
using ObraCircular.Models;

namespace ObraCircular.Controllers;

[ApiController, Route("api/transportadores"), Authorize]
public class TransportadoresController(ApplicationDbContext db) : ControllerBase
{
    public record TransportadorDto(string NomeEmpresa, string TipoVeiculo, decimal CapacidadeKg, string AreaAtendimento);
    [HttpPost, Authorize(Roles = "Transportador")]
    public async Task<IActionResult> Cadastrar(TransportadorDto dto)
    {
        var uid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (await db.Transportadores.AnyAsync(x => x.UsuarioId == uid)) return Conflict(new { mensagem = "Perfil de transportador já cadastrado." });
        var t = new Transportador { UsuarioId = uid, NomeEmpresa = dto.NomeEmpresa,
            TipoVeiculo = dto.TipoVeiculo, CapacidadeKg = dto.CapacidadeKg, AreaAtendimento = dto.AreaAtendimento };
        db.Transportadores.Add(t); await db.SaveChangesAsync();
        return Created("", t);
    }
}
