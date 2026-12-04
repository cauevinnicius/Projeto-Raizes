using RaizesDoNordeste.Domain.Enums;

namespace RaizesDoNordeste.Domain.Interfaces;

public record SolicitacaoPagamento(Guid PedidoId, decimal Valor, FormaPagamento Forma, string? TokenPagamento);

public record RespostaGateway(bool Aprovado, string Mensagem, string? CodigoTransacao);

// serviço externo de pagamento (no projeto é um mock, sem cobrança real)
public interface IGatewayPagamento
{
    Task<RespostaGateway> ProcessarAsync(SolicitacaoPagamento solicitacao, CancellationToken cancellationToken);
}
