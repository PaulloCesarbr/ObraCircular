using Microsoft.EntityFrameworkCore;
using ObraCircular.Data;
using ObraCircular.DTOs;
using ObraCircular.Models;

namespace ObraCircular.Services;

public class AnuncioService(ApplicationDbContext db)
{
    public async Task<List<AnuncioRespostaDto>> Listar(string? busca, string? cidade)
    {
        var query = db.Anuncios.Include(a => a.Material).Include(a => a.Vendedor)
            .Where(a => a.Status == StatusAnuncio.Ativo).AsQueryable();
        if (!string.IsNullOrWhiteSpace(busca))
            query = query.Where(a => a.Titulo.Contains(busca) || a.Material!.Nome.Contains(busca));
        if (!string.IsNullOrWhiteSpace(cidade))
            query = query.Where(a => a.Cidade.Contains(cidade));
        return await query.OrderByDescending(a => a.CriadoEm)
            .Select(a => new AnuncioRespostaDto(a.Id, a.Titulo, a.Descricao, a.Preco,
                a.Quantidade, a.Unidade, a.Cidade, a.Estado, a.Material!.Nome,
                a.Condicao.ToString(), a.Status.ToString(), a.Vendedor!.Nome, a.FotoUrl, a.CriadoEm))
            .ToListAsync();
    }
}
