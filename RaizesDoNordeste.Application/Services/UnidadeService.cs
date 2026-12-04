using RaizesDoNordeste.Application.Common;
using RaizesDoNordeste.Application.DTOs.Unidades;
using RaizesDoNordeste.Domain.Entities;
using RaizesDoNordeste.Domain.Interfaces;

namespace RaizesDoNordeste.Application.Services;

/// <summary>
/// Casos de uso de gestão das unidades da rede.
/// </summary>
public class UnidadeService
{
    private readonly IUnidadeRepository _repositorio;

    public UnidadeService(IUnidadeRepository repositorio) => _repositorio = repositorio;

    public async Task<PaginaResponse<UnidadeResponse>> ListarAsync(PaginacaoQuery paginacao, bool incluirInativas)
    {
        var (itens, total) = await _repositorio.ListarAsync(paginacao.Page, paginacao.Limit, incluirInativas);
        return PaginaResponse<UnidadeResponse>.Criar(itens.Select(Mapear).ToList(), paginacao.Page, paginacao.Limit, total);
    }

    public async Task<Resultado<UnidadeResponse>> ObterAsync(Guid id)
    {
        var unidade = await _repositorio.ObterPorIdAsync(id);
        return unidade is null
            ? Resultado<UnidadeResponse>.NaoEncontrado("Unidade não encontrada")
            : Resultado<UnidadeResponse>.Ok(Mapear(unidade));
    }

    public async Task<Resultado<UnidadeResponse>> CriarAsync(UnidadeRequest request)
    {
        var nome = request.Nome.Trim();
        if (await _repositorio.NomeEmUsoAsync(nome))
            return Resultado<UnidadeResponse>.Conflito("Já existe uma unidade com este nome");

        var unidade = new Unidade(nome, request.Endereco.Trim(), request.Telefone?.Trim() ?? string.Empty,
            request.Uf, request.Formato!.Value)
        {
            Ativa = request.Ativa
        };

        await _repositorio.AdicionarAsync(unidade);
        await _repositorio.SalvarAlteracoesAsync();

        return Resultado<UnidadeResponse>.Ok(Mapear(unidade));
    }

    public async Task<Resultado<UnidadeResponse>> AtualizarAsync(Guid id, UnidadeRequest request)
    {
        var unidade = await _repositorio.ObterPorIdAsync(id);
        if (unidade is null)
            return Resultado<UnidadeResponse>.NaoEncontrado("Unidade não encontrada");

        var nome = request.Nome.Trim();
        if (await _repositorio.NomeEmUsoAsync(nome, id))
            return Resultado<UnidadeResponse>.Conflito("Já existe uma unidade com este nome");

        unidade.Nome = nome;
        unidade.Endereco = request.Endereco.Trim();
        unidade.Telefone = request.Telefone?.Trim() ?? string.Empty;
        unidade.Uf = request.Uf.ToUpperInvariant();
        unidade.Formato = request.Formato!.Value;
        unidade.Ativa = request.Ativa;
        unidade.DataAtualizacao = DateTime.UtcNow;

        await _repositorio.SalvarAlteracoesAsync();
        return Resultado<UnidadeResponse>.Ok(Mapear(unidade));
    }

    private static UnidadeResponse Mapear(Unidade u) => new()
    {
        Id = u.Id,
        Nome = u.Nome,
        Endereco = u.Endereco,
        Telefone = u.Telefone,
        Uf = u.Uf,
        Formato = u.Formato,
        Ativa = u.Ativa
    };
}
