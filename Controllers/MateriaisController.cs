using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ObraCircular.Data;
using ObraCircular.Models;

namespace ObraCircular.Controllers;

[ApiController, Route("api/materiais")]
public class MateriaisController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Listar() => Ok(await db.Materiais.OrderBy(x => x.Categoria).ThenBy(x => x.Nome).ToListAsync());

    [HttpPost, Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Criar(Material material)
    {
        db.Materiais.Add(material); await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Obter), new { id = material.Id }, material);
    }

    [HttpGet("{id:int}"), AllowAnonymous]
    public async Task<IActionResult> Obter(int id)
    {
        var item = await db.Materiais.FindAsync(id);
        return item is null ? NotFound(new { mensagem = "Material não encontrado." }) : Ok(item);
    }
}
