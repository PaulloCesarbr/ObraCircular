using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ObraCircular.Data;
using ObraCircular.DTOs;
using ObraCircular.Models;
using ObraCircular.Services;

namespace ObraCircular.Controllers;

[ApiController, Route("api/anuncios")]
public class AnunciosController(ApplicationDbContext db, AnuncioService service) : ControllerBase
{
    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Listar([FromQuery] string? busca, [FromQuery] string? cidade)
        => Ok(await service.Listar(busca, cidade));

    [HttpGet("{id:int}"), AllowAnonymous]
    public async Task<IActionResult> Obter(int id)
    {
        var a = await db.Anuncios.Include(x => x.Material).Include(x => x.Vendedor)
            .Where(x => x.Id == id).Select(x => new AnuncioRespostaDto(x.Id, x.Titulo, x.Descricao,
            x.Preco, x.Quantidade, x.Unidade, x.Cidade, x.Estado, x.Material!.Nome,
            x.Condicao.ToString(), x.Status.ToString(), x.Vendedor!.Nome, x.FotoUrl, x.CriadoEm))
            .FirstOrDefaultAsync();
        return a is null ? NotFound() : Ok(a);
    }

    [HttpPost, Authorize(Roles = "Vendedor,Administrador")]
    public async Task<IActionResult> Criar(AnuncioCriarDto dto)
    {
        if (!await db.Materiais.AnyAsync(x => x.Id == dto.MaterialId))
            return BadRequest(new { mensagem = "Material inválido." });
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var a = new Anuncio { Titulo = dto.Titulo, Descricao = dto.Descricao, Preco = dto.Preco,
            Quantidade = dto.Quantidade, Unidade = dto.Unidade, Cidade = dto.Cidade,
            Estado = dto.Estado, MaterialId = dto.MaterialId, Condicao = dto.Condicao,
            FotoUrl = dto.FotoUrl, VendedorId = id };
        db.Anuncios.Add(a); await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Obter), new { id = a.Id }, new { a.Id, a.Titulo });
    }

    [HttpPut("{id:int}"), Authorize(Roles = "Vendedor,Administrador")]
    public async Task<IActionResult> Atualizar(int id, AnuncioAtualizarDto dto)
    {
        var a = await db.Anuncios.FindAsync(id);
        if (a is null) return NotFound();
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (a.VendedorId != userId && !User.IsInRole("Administrador")) return Forbid();
        a.Titulo = dto.Titulo; a.Descricao = dto.Descricao; a.Preco = dto.Preco;
        a.Quantidade = dto.Quantidade; a.Unidade = dto.Unidade; a.Cidade = dto.Cidade;
        a.Estado = dto.Estado; a.Condicao = dto.Condicao; a.Status = dto.Status; a.FotoUrl = dto.FotoUrl;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}"), Authorize(Roles = "Vendedor,Administrador")]
    public async Task<IActionResult> Excluir(int id)
    {
        var a = await db.Anuncios.FindAsync(id);
        if (a is null) return NotFound();
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (a.VendedorId != userId && !User.IsInRole("Administrador")) return Forbid();
        a.Status = StatusAnuncio.Inativo;
        await db.SaveChangesAsync();
        return NoContent();
    }
}
