using RaizesDoNordeste.Application.Common;
using RaizesDoNordeste.Application.DTOs.Pedidos;
using RaizesDoNordeste.Application.Security;
using RaizesDoNordeste.Domain.Entities;
using RaizesDoNordeste.Domain.Interfaces;

namespace RaizesDoNordeste.Application.Services;

/// <summary>
/// Casos de uso de pedidos: criação (com reserva de estoque), consulta e listagem com filtros.
/// </summary>
public class PedidoService
{
    private readonly IPedidoRepository _pedidos;
    private readonly IProdutoRepository _produtos;
    private readonly IUnidadeRepository _unidades;
    private readonly IEstoqueRepository _estoque;
    private readonly IUnitOfWork _uow;

    public PedidoService(IPedidoRepository pedidos, IProdutoRepository produtos, IUnidadeRepository unidades,
        IEstoqueRepository estoque, IUnitOfWork uow)
    {
        _pedidos = pedidos;
        _produtos = produtos;
        _unidades = unidades;
        _estoque = estoque;
        _uow = uow;
    }

    /// <summary>
    /// Cria o pedido em status AguardandoPagamento e reserva (baixa) o estoque da unidade.
    /// Pedido e baixa de estoque são gravados na mesma transação: ou tudo, ou nada.
    /// </summary>
    public async Task<Resultado<PedidoResponse>> CriarAsync(CriarPedidoRequest request, UsuarioAtual usuario)
    {
        var unidadeId = request.UnidadeId!.Value;
        var unidade = await _unidades.ObterPorIdAsync(unidadeId);
        if (unidade is null)
            return Resultado<PedidoResponse>.NaoEncontrado("Unidade não encontrada");
        if (!unidade.Ativa)
            return Resultado<PedidoResponse>.Conflito("Unidade inativa não recebe pedidos");

        // Itens repetidos do mesmo produto são somados
        var itens = request.Itens!
            .GroupBy(i => i.ProdutoId!.Value)
            .Select(g => (ProdutoId: g.Key, Quantidade: g.Sum(i => i.Quantidade)))
            .ToList();

        var produtos = (await _produtos.ObterPorIdsAsync(itens.Select(i => i.ProdutoId)))
            .Where(p => p.UnidadeId == unidadeId)
            .ToDictionary(p => p.Id);

        var inexistentes = itens.Where(i => !produtos.ContainsKey(i.ProdutoId)).Select(i => i.ProdutoId).ToList();
        if (inexistentes.Count > 0)
            return Resultado<PedidoResponse>.NaoEncontrado(
                $"Produto(s) não encontrado(s) no cardápio desta unidade: {string.Join(", ", inexistentes)}");

        var inativos = itens.Where(i => !produtos[i.ProdutoId].Ativo).Select(i => produtos[i.ProdutoId].Nome).ToList();
        if (inativos.Count > 0)
            return Resultado<PedidoResponse>.Conflito($"Produto(s) indisponível(is) no momento: {string.Join(", ", inativos)}");

        var pedido = new Pedido(usuario.Id, unidadeId, request.CanalPedido!.Value, request.Observacoes?.Trim() ?? string.Empty);
        foreach (var item in itens)
            pedido.AdicionarItem(produtos[item.ProdutoId], item.Quantidade);

        await _uow.IniciarTransacaoAsync();
        try
        {
            foreach (var item in itens)
            {
                if (!await _estoque.TentarBaixarAsync(unidadeId, item.ProdutoId, item.Quantidade))
                {
                    await _uow.DesfazerTransacaoAsync();
                    return Resultado<PedidoResponse>.Conflito(
                        $"Estoque insuficiente para o produto '{produtos[item.ProdutoId].Nome}'");
                }
            }

            await _pedidos.AdicionarAsync(pedido);
            await _uow.SalvarAlteracoesAsync();
            await _uow.ConfirmarTransacaoAsync();
        }
        catch
        {
            await _uow.DesfazerTransacaoAsync();
            throw;
        }

        pedido.Unidade = unidade;
        return Resultado<PedidoResponse>.Ok(Mapear(pedido));
    }

    /// <summary>
    /// Detalhe do pedido. Clientes só enxergam os próprios pedidos (404 para os demais,
    /// para não revelar a existência de pedidos de terceiros).
    /// </summary>
    public async Task<Resultado<PedidoResponse>> ObterAsync(Guid id, UsuarioAtual usuario)
    {
        var pedido = await _pedidos.ObterPorIdAsync(id);
        if (pedido is null || (!usuario.EhEquipe && pedido.UsuarioId != usuario.Id))
            return Resultado<PedidoResponse>.NaoEncontrado("Pedido não encontrado");

        return Resultado<PedidoResponse>.Ok(Mapear(pedido));
    }

    /// <summary>
    /// Lista pedidos com filtros. Para clientes, o filtro por usuário é aplicado automaticamente.
    /// </summary>
    public async Task<PaginaResponse<PedidoResponse>> ListarAsync(PedidoFiltroQuery query, UsuarioAtual usuario)
    {
        var filtro = new PedidoFiltro(
            query.Page,
            query.Limit,
            UsuarioId: usuario.EhEquipe ? null : usuario.Id,
            UnidadeId: query.UnidadeId,
            Canal: query.CanalPedido,
            Status: query.Status);

        var (itens, total) = await _pedidos.ListarAsync(filtro);
        return PaginaResponse<PedidoResponse>.Criar(itens.Select(Mapear).ToList(), query.Page, query.Limit, total);
    }

    internal static PedidoResponse Mapear(Pedido p) => new()
    {
        Id = p.Id,
        UsuarioId = p.UsuarioId,
        UnidadeId = p.UnidadeId,
        UnidadeNome = p.Unidade?.Nome ?? string.Empty,
        CanalPedido = p.CanalPedido,
        StatusPedido = p.StatusPedido,
        ValorTotal = p.ValorTotal,
        Observacoes = p.Observacoes,
        DataCriacao = p.DataCriacao,
        DataAtualizacao = p.DataAtualizacao,
        Itens = p.Itens.Select(i => new ItemPedidoResponse
        {
            ProdutoId = i.ProdutoId,
            NomeProduto = i.Produto?.Nome ?? string.Empty,
            Quantidade = i.Quantidade,
            PrecoUnitario = i.PrecoUnitario,
            Desconto = i.Desconto,
            Subtotal = i.SubTotal
        }).ToList()
    };
}
