using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ObraCircular.Data;
using ObraCircular.DTOs;
using ObraCircular.Models;
using ObraCircular.Services;

namespace ObraCircular.Controllers;

[ApiController, Route("api/fretes"), Authorize]
public class FretesController(ApplicationDbContext db, FreteService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Solicitar(FreteCriarDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var (frete, erro) = await service.Solicitar(dto, userId);
        return erro != null ? BadRequest(new { mensagem = erro }) : Created($"/api/fretes/{frete!.Id}", frete);
    }

    [HttpGet("disponiveis"), Authorize(Roles = "Transportador,Administrador")]
    public async Task<IActionResult> Disponiveis()
        => Ok(await db.Fretes.Include(x => x.Anuncio).Where(x => x.Status == StatusFrete.Solicitado || x.Status == StatusFrete.Cotado).ToListAsync());

    [HttpPost("{id:int}/aceitar"), Authorize(Roles = "Transportador,Administrador")]
    public async Task<IActionResult> Aceitar(int id)
    {
        var uid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var t = await db.Transportadores.FirstOrDefaultAsync(x => x.UsuarioId == uid && x.Ativo);
        if (t is null && !User.IsInRole("Administrador")) return BadRequest(new { mensagem = "Cadastre um perfil de transportador ativo." });
        var f = await db.Fretes.FindAsync(id);
        if (f is null) return NotFound();
        if (f.Status != StatusFrete.Solicitado && f.Status != StatusFrete.Cotado) return Conflict(new { mensagem = "Frete não está disponível." });
        f.TransportadorId = t?.Id; f.Status = StatusFrete.Aceito;
        db.Entregas.Add(new Entrega { FreteId = id, Status = "Transportador aceitou o serviço" });
        await db.SaveChangesAsync();
        return Ok(f);
    }

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> AtualizarStatus(int id, FreteStatusDto dto)
    {
        var uid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var (frete, erro) = await service.AtualizarStatus(id, dto, uid, User.IsInRole("Administrador"));
        if (erro == "Frete não encontrado.") return NotFound(new { mensagem = erro });
        if (erro != null) return Forbid();
        return Ok(frete);
    }

    [HttpGet("{id:int}/historico")]
    public async Task<IActionResult> Historico(int id)
    {
        var uid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var f = await db.Fretes.Include(x => x.Entregas).FirstOrDefaultAsync(x => x.Id == id);
        if (f is null) return NotFound();
        var t = await db.Transportadores.FirstOrDefaultAsync(x => x.Id == f.TransportadorId);
        if (f.SolicitanteId != uid && t?.UsuarioId != uid && !User.IsInRole("Administrador")) return Forbid();
        return Ok(f.Entregas.OrderBy(x => x.RegistradoEm));
    }
}
