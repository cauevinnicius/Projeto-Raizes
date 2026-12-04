using Microsoft.Extensions.Options;
using Moq;
using RaizesDoNordeste.Application.Common;
using RaizesDoNordeste.Application.DTOs.Pagamentos;
using RaizesDoNordeste.Application.Security;
using RaizesDoNordeste.Application.Services;
using RaizesDoNordeste.Application.Settings;
using RaizesDoNordeste.Domain.Entities;
using RaizesDoNordeste.Domain.Enums;
using RaizesDoNordeste.Domain.Exceptions;
using RaizesDoNordeste.Domain.Interfaces;
using Xunit;

namespace RaizesDoNordeste.Tests.Services;

public class PagamentoServiceTests
{
    private readonly Mock<IPedidoRepository> _pedidos = new();
    private readonly Mock<IPagamentoRepository> _pagamentos = new();
    private readonly Mock<IEstoqueRepository> _estoque = new();
    private readonly Mock<IGatewayPagamento> _gateway = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly PagamentoService _service;
    private readonly Pedido _pedido;

    private static readonly UsuarioAtual Cliente = new("cliente-1", new[] { Roles.Cliente });

    public PagamentoServiceTests()
    {
        var config = Options.Create(new PagamentoSettings { TimeoutSegundos = 1, MaxTentativas = 2 });
        _service = new PagamentoService(_pedidos.Object, _pagamentos.Object, _estoque.Object,
            _gateway.Object, _uow.Object, config);

        var unidadeId = Guid.NewGuid();
        _pedido = new Pedido("cliente-1", unidadeId, CanalPedido.APP);
        _pedido.AdicionarItem(new Produto(unidadeId, "Tapioca", "", 10m), 2);
        _pedidos.Setup(p => p.ObterPorIdAsync(_pedido.Id)).ReturnsAsync(_pedido);
    }

    private CriarPagamentoRequest Request(FormaPagamento forma = FormaPagamento.PIX, string? token = null)
        => new() { PedidoId = _pedido.Id, FormaPagamento = forma, TokenPagamento = token };

    private void GatewayResponde(bool aprovado)
        => _gateway.Setup(g => g.ProcessarAsync(It.IsAny<SolicitacaoPagamento>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RespostaGateway(aprovado, aprovado ? "ok" : "recusado", "MOCK-1"));

    [Fact]
    public async Task Pagar_Aprovado_DeveMarcarPedidoComoPago()
    {
        GatewayResponde(aprovado: true);

        var resultado = await _service.ProcessarAsync(Request(), Cliente);

        Assert.True(resultado.Sucesso);
        Assert.False(resultado.Valor!.JaProcessado);
        Assert.Equal(StatusPagamento.Aprovado, resultado.Valor.Pagamento.StatusPagamento);
        Assert.Equal(StatusPedido.Pago, _pedido.StatusPedido);
        Assert.Equal(20m, resultado.Valor.Pagamento.ValorProcessado);
        _estoque.Verify(e => e.DevolverAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task Pagar_Recusado_DeveMarcarPedidoRecusadoEDevolverEstoque()
    {
        GatewayResponde(aprovado: false);

        var resultado = await _service.ProcessarAsync(Request(FormaPagamento.CREDITO, "tok_recusado"), Cliente);

        Assert.True(resultado.Sucesso);
        Assert.Equal(StatusPagamento.Recusado, resultado.Valor!.Pagamento.StatusPagamento);
        Assert.Equal(StatusPedido.PagamentoRecusado, _pedido.StatusPedido);
        _estoque.Verify(e => e.DevolverAsync(_pedido.UnidadeId, It.IsAny<Guid>(), 2), Times.Once);
    }

    [Fact]
    public async Task Pagar_PedidoJaPago_NaoDeveChamarGatewayDeNovo()
    {
        GatewayResponde(aprovado: true);
        await _service.ProcessarAsync(Request(), Cliente);
        _pedido.Pagamento = new Pagamento(_pedido.Id, 20m, FormaPagamento.PIX);
        _pedido.Pagamento.RegistrarTentativa(StatusPagamento.Aprovado, "ok", "MOCK-1");

        var segunda = await _service.ProcessarAsync(Request(), Cliente);

        Assert.True(segunda.Valor!.JaProcessado);
        _gateway.Verify(g => g.ProcessarAsync(It.IsAny<SolicitacaoPagamento>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Pagar_GatewayIndisponivel_DeveTentarDuasVezesERetornar503()
    {
        _gateway.Setup(g => g.ProcessarAsync(It.IsAny<SolicitacaoPagamento>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new GatewayIndisponivelException("fora do ar"));

        var resultado = await _service.ProcessarAsync(Request(), Cliente);

        Assert.Equal(TipoFalha.ServicoIndisponivel, resultado.Falha);
        Assert.Equal(StatusPedido.AguardandoPagamento, _pedido.StatusPedido);
        _gateway.Verify(g => g.ProcessarAsync(It.IsAny<SolicitacaoPagamento>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Pagar_GatewayDemoraMaisQueOTimeout_DeveRetornar503()
    {
        _gateway.Setup(g => g.ProcessarAsync(It.IsAny<SolicitacaoPagamento>(), It.IsAny<CancellationToken>()))
            .Returns(async (SolicitacaoPagamento _, CancellationToken ct) =>
            {
                await Task.Delay(TimeSpan.FromSeconds(10), ct);
                return new RespostaGateway(true, "ok", "MOCK-1");
            });

        var resultado = await _service.ProcessarAsync(Request(), Cliente);

        Assert.Equal(TipoFalha.ServicoIndisponivel, resultado.Falha);
        Assert.Equal(StatusPedido.AguardandoPagamento, _pedido.StatusPedido);
    }

    [Fact]
    public async Task Pagar_CartaoSemToken_DeveRetornarErroDeValidacao()
    {
        var resultado = await _service.ProcessarAsync(Request(FormaPagamento.CREDITO, token: null), Cliente);

        Assert.Equal(TipoFalha.Validacao, resultado.Falha);
    }

    [Fact]
    public async Task Pagar_PedidoCancelado_DeveRetornarConflito()
    {
        _pedido.StatusPedido = StatusPedido.Cancelado;

        var resultado = await _service.ProcessarAsync(Request(), Cliente);

        Assert.Equal(TipoFalha.Conflito, resultado.Falha);
    }

    [Fact]
    public async Task Pagar_PedidoDeOutroCliente_DeveRetornarNaoEncontrado()
    {
        var outro = new UsuarioAtual("cliente-2", new[] { Roles.Cliente });

        var resultado = await _service.ProcessarAsync(Request(), outro);

        Assert.Equal(TipoFalha.NaoEncontrado, resultado.Falha);
    }
}
