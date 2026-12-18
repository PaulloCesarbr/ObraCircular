using Microsoft.EntityFrameworkCore;
using ObraCircular.Data;
using ObraCircular.DTOs;
using ObraCircular.Models;

namespace ObraCircular.Services;

public class FreteService(ApplicationDbContext db)
{
    public async Task<(Frete? Frete, string? Erro)> Solicitar(FreteCriarDto dto, int solicitanteId)
    {
        var anuncio = await db.Anuncios.FindAsync(dto.AnuncioId);
        if (anuncio is null || anuncio.Status != StatusAnuncio.Ativo) return (null, "Anúncio indisponível.");
        var frete = new Frete { AnuncioId = dto.AnuncioId, SolicitanteId = solicitanteId,
            Origem = dto.Origem, Destino = dto.Destino };
        db.Fretes.Add(frete);
        db.Entregas.Add(new Entrega { Frete = frete, Status = "Frete solicitado" });
        await db.SaveChangesAsync();
        return (frete, null);
    }
    public async Task<(Frete? Frete, string? Erro)> AtualizarStatus(int id, FreteStatusDto dto, int usuarioId, bool admin)
    {
        var frete = await db.Fretes.Include(f => f.Transportador).ThenInclude(t => t!.Usuario)
            .FirstOrDefaultAsync(f => f.Id == id);
        if (frete is null) return (null, "Frete não encontrado.");
        var pode = admin || frete.SolicitanteId == usuarioId || frete.Transportador?.UsuarioId == usuarioId;
        if (!pode) return (null, "Você não tem permissão para alterar este frete.");
        if (!Enum.IsDefined(dto.Status)) return (null, "Status inválido.");
        frete.Status = dto.Status;
        if (dto.Status == StatusFrete.Entregue) frete.DataEntrega = DateTime.UtcNow;
        db.Entregas.Add(new Entrega { FreteId = id, Status = dto.Status.ToString(), Observacao = dto.Observacao });
        await db.SaveChangesAsync();
        return (frete, null);
    }
}
