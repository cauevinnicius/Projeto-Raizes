using Microsoft.Extensions.Options;
using RaizesDoNordeste.Application.Common;
using RaizesDoNordeste.Application.DTOs.Pagamentos;
using RaizesDoNordeste.Application.Security;
using RaizesDoNordeste.Application.Settings;
using RaizesDoNordeste.Domain.Entities;
using RaizesDoNordeste.Domain.Enums;
using RaizesDoNordeste.Domain.Exceptions;
using RaizesDoNordeste.Domain.Interfaces;

namespace RaizesDoNordeste.Application.Services;

public class PagamentoService
{
    private readonly IPedidoRepository _pedidos;
    private readonly IPagamentoRepository _pagamentos;
    private readonly IEstoqueRepository _estoque;
    private readonly IGatewayPagamento _gateway;
    private readonly IUnitOfWork _uow;
    private readonly PagamentoSettings _config;

    public PagamentoService(IPedidoRepository pedidos, IPagamentoRepository pagamentos, IEstoqueRepository estoque,
        IGatewayPagamento gateway, IUnitOfWork uow, IOptions<PagamentoSettings> config)
    {
        _pedidos = pedidos;
        _pagamentos = pagamentos;
        _estoque = estoque;
        _gateway = gateway;
        _uow = uow;
        _config = config.Value;
    }

    public async Task<Resultado<PagamentoProcessado>> ProcessarAsync(CriarPagamentoRequest request, UsuarioAtual usuario)
    {
        var pedido = await _pedidos.ObterPorIdAsync(request.PedidoId!.Value);
        if (pedido is null || (!usuario.EhEquipe && pedido.UsuarioId != usuario.Id))
            return Resultado<PagamentoProcessado>.NaoEncontrado("Pedido não encontrado");

        var forma = request.FormaPagamento!.Value;
        if (forma != FormaPagamento.PIX && string.IsNullOrWhiteSpace(request.TokenPagamento))
            return Resultado<PagamentoProcessado>.Invalido("tokenPagamento é obrigatório para pagamento com cartão");

        // idempotência: se o pedido já teve o pagamento finalizado, devolve o mesmo resultado
        // em vez de cobrar de novo
        var pagamento = pedido.Pagamento;
        if (pagamento is not null && pagamento.StatusPagamento != StatusPagamento.Pendente)
            return Resultado<PagamentoProcessado>.Ok(new PagamentoProcessado(Mapear(pagamento, pedido), JaProcessado: true));

        if (!pedido.AguardandoPagamento)
            return Resultado<PagamentoProcessado>.Conflito(
                $"O pedido está com status {pedido.StatusPedido} e não pode ser pago");

        if (pagamento is null)
        {
            pagamento = new Pagamento(pedido.Id, pedido.ValorTotal, forma);
            await _pagamentos.AdicionarAsync(pagamento);
        }
        else
        {
            pagamento.FormaPagamento = forma; // nova tentativa depois de falha de comunicação
        }

        var solicitacao = new SolicitacaoPagamento(pedido.Id, pedido.ValorTotal, forma, request.TokenPagamento);
        var (resposta, erro) = await ChamarGatewayAsync(solicitacao);

        if (resposta is null)
        {
            // gateway fora do ar: o pedido continua aguardando e o cliente pode tentar de novo
            pagamento.RegistrarTentativa(StatusPagamento.Pendente, erro, null);
            await _uow.SalvarAlteracoesAsync();
            return Resultado<PagamentoProcessado>.Indisponivel(
                "Serviço de pagamento indisponível no momento. Tente novamente em instantes.");
        }

        await _uow.IniciarTransacaoAsync();
        try
        {
            if (resposta.Aprovado)
            {
                pagamento.RegistrarTentativa(StatusPagamento.Aprovado, resposta.Mensagem, resposta.CodigoTransacao);
                pedido.MarcarComoPago();
            }
            else
            {
                pagamento.RegistrarTentativa(StatusPagamento.Recusado, resposta.Mensagem, resposta.CodigoTransacao);
                pedido.MarcarPagamentoRecusado();

                // pagamento recusado: devolve o estoque que foi reservado na criação do pedido
                foreach (var item in pedido.Itens)
                    await _estoque.DevolverAsync(pedido.UnidadeId, item.ProdutoId, item.Quantidade);
            }

            await _uow.SalvarAlteracoesAsync();
            await _uow.ConfirmarTransacaoAsync();
        }
        catch
        {
            await _uow.DesfazerTransacaoAsync();
            throw;
        }

        return Resultado<PagamentoProcessado>.Ok(new PagamentoProcessado(Mapear(pagamento, pedido), JaProcessado: false));
    }

    public async Task<Resultado<PagamentoResponse>> ObterPorPedidoAsync(Guid pedidoId, UsuarioAtual usuario)
    {
        var pedido = await _pedidos.ObterPorIdAsync(pedidoId);
        if (pedido is null || (!usuario.EhEquipe && pedido.UsuarioId != usuario.Id))
            return Resultado<PagamentoResponse>.NaoEncontrado("Pedido não encontrado");

        var pagamento = pedido.Pagamento ?? await _pagamentos.ObterPorPedidoAsync(pedidoId);
        return pagamento is null
            ? Resultado<PagamentoResponse>.NaoEncontrado("Este pedido ainda não tem pagamento")
            : Resultado<PagamentoResponse>.Ok(Mapear(pagamento, pedido));
    }

    // tenta falar com o gateway respeitando o timeout; se falhar por comunicação, tenta de novo
    private async Task<(RespostaGateway? Resposta, string Erro)> ChamarGatewayAsync(SolicitacaoPagamento solicitacao)
    {
        var erro = string.Empty;

        for (var tentativa = 1; tentativa <= _config.MaxTentativas; tentativa++)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(_config.TimeoutSegundos));
            try
            {
                return (await _gateway.ProcessarAsync(solicitacao, timeout.Token), string.Empty);
            }
            catch (OperationCanceledException)
            {
                erro = "Tempo de resposta do gateway esgotado";
            }
            catch (GatewayIndisponivelException ex)
            {
                erro = ex.Message;
            }
        }

        return (null, erro);
    }

    private static PagamentoResponse Mapear(Pagamento p, Pedido pedido) => new()
    {
        Id = p.Id,
        PedidoId = p.PedidoId,
        FormaPagamento = p.FormaPagamento,
        StatusPagamento = p.StatusPagamento,
        ValorProcessado = p.ValorProcessado,
        CodigoTransacao = p.CodigoTransacao,
        Mensagem = p.Resultado,
        Tentativas = p.Tentativas,
        StatusPedido = pedido.StatusPedido,
        DataCriacao = p.DataCriacao,
        DataAtualizacao = p.DataAtualizacao
    };
}
