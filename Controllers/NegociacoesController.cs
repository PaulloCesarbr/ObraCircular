using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ObraCircular.Data;
using ObraCircular.DTOs;
using ObraCircular.Models;

namespace ObraCircular.Controllers;

[ApiController, Route("api/negociacoes"), Authorize]
public class NegociacoesController(ApplicationDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Criar(NegociacaoCriarDto dto)
    {
        var anuncio = await db.Anuncios.FindAsync(dto.AnuncioId);
        if (anuncio is null || anuncio.Status != StatusAnuncio.Ativo) return BadRequest(new { mensagem = "Anúncio indisponível." });
        var comprador = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (anuncio.VendedorId == comprador) return BadRequest(new { mensagem = "Não é possível negociar seu próprio anúncio." });
        if (dto.Quantidade > anuncio.Quantidade) return BadRequest(new { mensagem = "Quantidade solicitada superior à disponível." });
        var n = new Negociacao { AnuncioId = dto.AnuncioId, CompradorId = comprador,
            Tipo = dto.Tipo, Quantidade = dto.Quantidade, Observacao = dto.Observacao };
        db.Negociacoes.Add(n); await db.SaveChangesAsync();
        return Created($"/api/negociacoes/{n.Id}", n);
    }
    [HttpGet("minhas")]
    public async Task<IActionResult> Minhas()
    {
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var items = await db.Negociacoes.Include(x => x.Anuncio)
            .Where(x => x.CompradorId == id || x.Anuncio!.VendedorId == id).ToListAsync();
        return Ok(items);
    }
}
