using RaizesDoNordeste.Application.Common;
using RaizesDoNordeste.Application.DTOs.Produtos;
using RaizesDoNordeste.Domain.Entities;
using RaizesDoNordeste.Domain.Enums;
using RaizesDoNordeste.Domain.Interfaces;

namespace RaizesDoNordeste.Application.Services;

/// <summary>
/// Casos de uso do cardápio por unidade.
/// </summary>
public class ProdutoService
{
    /// <summary>
    /// Regra de negócio: unidades de formato reduzido operam com cardápio enxuto.
    /// </summary>
    public const int LimiteCardapioFormatoReduzido = 15;

    private readonly IProdutoRepository _produtos;
    private readonly IUnidadeRepository _unidades;

    public ProdutoService(IProdutoRepository produtos, IUnidadeRepository unidades)
    {
        _produtos = produtos;
        _unidades = unidades;
    }

    /// <summary>
    /// Cardápio público da unidade: somente produtos ativos de unidades ativas.
    /// </summary>
    public async Task<Resultado<PaginaResponse<ProdutoResponse>>> ListarCardapioAsync(Guid unidadeId, PaginacaoQuery paginacao)
    {
        var unidade = await _unidades.ObterPorIdAsync(unidadeId);
        if (unidade is null || !unidade.Ativa)
            return Resultado<PaginaResponse<ProdutoResponse>>.NaoEncontrado("Unidade não encontrada");

        var (itens, total) = await _produtos.ListarPorUnidadeAsync(unidadeId, paginacao.Page, paginacao.Limit, apenasAtivos: true);
        var pagina = PaginaResponse<ProdutoResponse>.Criar(itens.Select(Mapear).ToList(), paginacao.Page, paginacao.Limit, total);
        return Resultado<PaginaResponse<ProdutoResponse>>.Ok(pagina);
    }

    public async Task<Resultado<ProdutoResponse>> ObterAsync(Guid id)
    {
        var produto = await _produtos.ObterPorIdAsync(id);
        return produto is null
            ? Resultado<ProdutoResponse>.NaoEncontrado("Produto não encontrado")
            : Resultado<ProdutoResponse>.Ok(Mapear(produto));
    }

    public async Task<Resultado<ProdutoResponse>> CriarAsync(Guid unidadeId, CriarProdutoRequest request)
    {
        var unidade = await _unidades.ObterPorIdAsync(unidadeId);
        if (unidade is null)
            return Resultado<ProdutoResponse>.NaoEncontrado("Unidade não encontrada");

        var nome = request.Nome.Trim();
        if (await _produtos.NomeEmUsoNaUnidadeAsync(unidadeId, nome))
            return Resultado<ProdutoResponse>.Conflito("Já existe um produto com este nome nesta unidade");

        if (unidade.Formato == FormatoUnidade.Reduzido)
        {
            var (_, totalAtivos) = await _produtos.ListarPorUnidadeAsync(unidadeId, 1, 1, apenasAtivos: true);
            if (totalAtivos >= LimiteCardapioFormatoReduzido)
                return Resultado<ProdutoResponse>.Conflito(
                    $"Unidades de formato reduzido podem ter no máximo {LimiteCardapioFormatoReduzido} produtos ativos");
        }

        var produto = new Produto(unidadeId, nome, request.Descricao?.Trim() ?? string.Empty, request.Preco!.Value);
        var estoque = new Estoque(unidadeId, produto.Id, request.EstoqueInicial, request.EstoqueMinimo);
        produto.Estoques.Add(estoque);

        await _produtos.AdicionarAsync(produto, estoque);
        await _produtos.SalvarAlteracoesAsync();

        return Resultado<ProdutoResponse>.Ok(Mapear(produto));
    }

    public async Task<Resultado<ProdutoResponse>> AtualizarAsync(Guid id, AtualizarProdutoRequest request)
    {
        var produto = await _produtos.ObterPorIdAsync(id);
        if (produto is null)
            return Resultado<ProdutoResponse>.NaoEncontrado("Produto não encontrado");

        var nome = request.Nome.Trim();
        if (await _produtos.NomeEmUsoNaUnidadeAsync(produto.UnidadeId, nome, id))
            return Resultado<ProdutoResponse>.Conflito("Já existe um produto com este nome nesta unidade");

        produto.Nome = nome;
        produto.Descricao = request.Descricao?.Trim() ?? string.Empty;
        produto.Preco = request.Preco!.Value;
        produto.Ativo = request.Ativo;
        produto.DataAtualizacao = DateTime.UtcNow;

        await _produtos.SalvarAlteracoesAsync();
        return Resultado<ProdutoResponse>.Ok(Mapear(produto));
    }

    private static ProdutoResponse Mapear(Produto p)
    {
        var quantidade = p.Estoques.Where(e => e.UnidadeId == p.UnidadeId).Sum(e => e.Quantidade);
        return new ProdutoResponse
        {
            Id = p.Id,
            UnidadeId = p.UnidadeId,
            Nome = p.Nome,
            Descricao = p.Descricao,
            Preco = p.Preco,
            Ativo = p.Ativo,
            QuantidadeEmEstoque = quantidade,
            Disponivel = p.Ativo && quantidade > 0
        };
    }
}
