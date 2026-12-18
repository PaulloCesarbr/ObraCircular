using System.ComponentModel.DataAnnotations;
using ObraCircular.Models;

namespace ObraCircular.DTOs;

public record AnuncioCriarDto([Required, MaxLength(120)] string Titulo,
    [MaxLength(1000)] string? Descricao, [Range(0, 100000000)] decimal Preco,
    [Range(0.01, 100000)] decimal Quantidade, [Required] string Unidade,
    [Required] string Cidade, string Estado, int MaterialId, CondicaoMaterial Condicao,
    string? FotoUrl);
public record AnuncioAtualizarDto([Required, MaxLength(120)] string Titulo,
    [MaxLength(1000)] string? Descricao, [Range(0, 100000000)] decimal Preco,
    [Range(0.01, 100000)] decimal Quantidade, string Unidade, string Cidade,
    string Estado, CondicaoMaterial Condicao, StatusAnuncio Status, string? FotoUrl);
public record AnuncioRespostaDto(int Id, string Titulo, string? Descricao, decimal Preco,
    decimal Quantidade, string Unidade, string Cidade, string Estado, string Material,
    string Condicao, string Status, string Vendedor, string? FotoUrl, DateTime CriadoEm);
public record NegociacaoCriarDto([Range(1, int.MaxValue)] int AnuncioId,
    TipoNegociacao Tipo, [Range(0.01, 100000)] decimal Quantidade, string? Observacao);
public record FreteCriarDto([Range(1, int.MaxValue)] int AnuncioId,
    [Required] string Origem, [Required] string Destino);
public record FreteCotacaoDto([Range(0, 1000000)] decimal Valor);
public record FreteStatusDto(ObraCircular.Models.StatusFrete Status, string? Observacao);
