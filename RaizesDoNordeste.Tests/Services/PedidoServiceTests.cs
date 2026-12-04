using Moq;
using RaizesDoNordeste.Application.Common;
using RaizesDoNordeste.Application.DTOs.Pedidos;
using RaizesDoNordeste.Application.Security;
using RaizesDoNordeste.Application.Services;
using RaizesDoNordeste.Domain.Entities;
using RaizesDoNordeste.Domain.Enums;
using RaizesDoNordeste.Domain.Interfaces;
using Xunit;

namespace RaizesDoNordeste.Tests.Services;

public class PedidoServiceTests
{
    private readonly Mock<IPedidoRepository> _pedidos = new();
    private readonly Mock<IProdutoRepository> _produtos = new();
    private readonly Mock<IUnidadeRepository> _unidades = new();
    private readonly Mock<IEstoqueRepository> _estoque = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly PedidoService _service;

    private readonly Unidade _unidade = new("Fortaleza Centro", "Rua A", "", "CE");
    private readonly Produto _tapioca;
    private readonly Produto _cuscuz;

    private static readonly UsuarioAtual Cliente = new("cliente-1", new[] { Roles.Cliente });
    private static readonly UsuarioAtual Atendente = new("atendente-1", new[] { Roles.Atendente });

    public PedidoServiceTests()
    {
        _service = new PedidoService(_pedidos.Object, _produtos.Object, _unidades.Object, _estoque.Object, _uow.Object);

        _tapioca = new Produto(_unidade.Id, "Tapioca", "", 10.00m);
        _cuscuz = new Produto(_unidade.Id, "Cuscuz", "", 15.50m);

        _unidades.Setup(u => u.ObterPorIdAsync(_unidade.Id)).ReturnsAsync(_unidade);
        _produtos.Setup(p => p.ObterPorIdsAsync(It.IsAny<IEnumerable<Guid>>()))
            .ReturnsAsync(new List<Produto> { _tapioca, _cuscuz });
        _estoque.Setup(e => e.TentarBaixarAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<int>())).ReturnsAsync(true);
    }

    private CriarPedidoRequest Request(params (Guid ProdutoId, int Qtd)[] itens) => new()
    {
        UnidadeId = _unidade.Id,
        CanalPedido = CanalPedido.APP,
        Itens = itens.Select(i => new ItemPedidoRequest { ProdutoId = i.ProdutoId, Quantidade = i.Qtd }).ToList()
    };

    [Fact]
    public async Task Criar_PedidoValido_DeveCalcularTotalPeloCardapioEConfirmarTransacao()
    {
        var resultado = await _service.CriarAsync(Request((_tapioca.Id, 2), (_cuscuz.Id, 1)), Cliente);

        Assert.True(resultado.Sucesso);
        Assert.Equal(35.50m, resultado.Valor!.ValorTotal); // 2 x 10,00 + 1 x 15,50
        Assert.Equal(StatusPedido.AguardandoPagamento, resultado.Valor.StatusPedido);
        Assert.Equal(CanalPedido.APP, resultado.Valor.CanalPedido);
        Assert.Equal("cliente-1", resultado.Valor.UsuarioId);
        _uow.Verify(u => u.ConfirmarTransacaoAsync(), Times.Once);
    }

    [Fact]
    public async Task Criar_ItensRepetidos_DeveSomarQuantidades()
    {
        var resultado = await _service.CriarAsync(Request((_tapioca.Id, 1), (_tapioca.Id, 2)), Cliente);

        Assert.True(resultado.Sucesso);
        Assert.Single(resultado.Valor!.Itens);
        Assert.Equal(3, resultado.Valor.Itens[0].Quantidade);
        _estoque.Verify(e => e.TentarBaixarAsync(_unidade.Id, _tapioca.Id, 3), Times.Once);
    }

    [Fact]
    public async Task Criar_EstoqueInsuficiente_DeveRetornarConflitoEDesfazerTransacao()
    {
        _estoque.Setup(e => e.TentarBaixarAsync(_unidade.Id, _cuscuz.Id, It.IsAny<int>())).ReturnsAsync(false);

        var resultado = await _service.CriarAsync(Request((_tapioca.Id, 1), (_cuscuz.Id, 99)), Cliente);

        Assert.Equal(TipoFalha.Conflito, resultado.Falha);
        Assert.Contains("Cuscuz", resultado.Mensagem);
        _uow.Verify(u => u.DesfazerTransacaoAsync(), Times.Once);
        _pedidos.Verify(p => p.AdicionarAsync(It.IsAny<Pedido>()), Times.Never);
    }

    [Fact]
    public async Task Criar_ProdutoDeOutraUnidade_DeveRetornarNaoEncontrado()
    {
        var produtoOutraUnidade = new Produto(Guid.NewGuid(), "Acarajé", "", 18m);
        _produtos.Setup(p => p.ObterPorIdsAsync(It.IsAny<IEnumerable<Guid>>()))
            .ReturnsAsync(new List<Produto> { produtoOutraUnidade });

        var resultado = await _service.CriarAsync(Request((produtoOutraUnidade.Id, 1)), Cliente);

        Assert.Equal(TipoFalha.NaoEncontrado, resultado.Falha);
        _uow.Verify(u => u.IniciarTransacaoAsync(), Times.Never);
    }

    [Fact]
    public async Task Criar_ProdutoInativo_DeveRetornarConflito()
    {
        _tapioca.Ativo = false;

        var resultado = await _service.CriarAsync(Request((_tapioca.Id, 1)), Cliente);

        Assert.Equal(TipoFalha.Conflito, resultado.Falha);
    }

    [Fact]
    public async Task Criar_UnidadeInativa_DeveRetornarConflito()
    {
        _unidade.Ativa = false;

        var resultado = await _service.CriarAsync(Request((_tapioca.Id, 1)), Cliente);

        Assert.Equal(TipoFalha.Conflito, resultado.Falha);
    }

    [Fact]
    public async Task Obter_PedidoDeOutroCliente_DeveRetornarNaoEncontrado()
    {
        var pedido = new Pedido("outro-cliente", _unidade.Id, CanalPedido.WEB);
        _pedidos.Setup(p => p.ObterPorIdAsync(pedido.Id)).ReturnsAsync(pedido);

        var resultado = await _service.ObterAsync(pedido.Id, Cliente);

        Assert.Equal(TipoFalha.NaoEncontrado, resultado.Falha);
    }

    [Fact]
    public async Task Obter_PedidoDeClienteComoAtendente_DeveRetornarPedido()
    {
        var pedido = new Pedido("outro-cliente", _unidade.Id, CanalPedido.BALCAO);
        _pedidos.Setup(p => p.ObterPorIdAsync(pedido.Id)).ReturnsAsync(pedido);

        var resultado = await _service.ObterAsync(pedido.Id, Atendente);

        Assert.True(resultado.Sucesso);
    }

    [Fact]
    public async Task Listar_ComoCliente_DeveFiltrarPeloProprioUsuarioECanal()
    {
        _pedidos.Setup(p => p.ListarAsync(It.IsAny<PedidoFiltro>()))
            .ReturnsAsync((new List<Pedido>(), 0));

        await _service.ListarAsync(new PedidoFiltroQuery { CanalPedido = CanalPedido.TOTEM }, Cliente);

        _pedidos.Verify(p => p.ListarAsync(It.Is<PedidoFiltro>(f =>
            f.UsuarioId == "cliente-1" && f.Canal == CanalPedido.TOTEM)), Times.Once);
    }

    [Fact]
    public async Task Listar_ComoAtendente_NaoDeveFiltrarPorUsuario()
    {
        _pedidos.Setup(p => p.ListarAsync(It.IsAny<PedidoFiltro>()))
            .ReturnsAsync((new List<Pedido>(), 0));

        await _service.ListarAsync(new PedidoFiltroQuery(), Atendente);

        _pedidos.Verify(p => p.ListarAsync(It.Is<PedidoFiltro>(f => f.UsuarioId == null)), Times.Once);
    }
}
