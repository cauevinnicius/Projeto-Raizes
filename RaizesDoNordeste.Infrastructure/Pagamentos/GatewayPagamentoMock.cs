using RaizesDoNordeste.Domain.Enums;
using RaizesDoNordeste.Domain.Exceptions;
using RaizesDoNordeste.Domain.Interfaces;

namespace RaizesDoNordeste.Infrastructure.Pagamentos;

// Simula um gateway de pagamento externo. Nenhuma cobrança real é feita.
// O resultado depende do tokenPagamento, como nos ambientes de teste dos gateways reais:
//   tok_recusado     -> pagamento recusado
//   tok_indisponivel -> gateway fora do ar
//   tok_lento        -> gateway demora mais que o timeout
//   qualquer outro (ou PIX sem token) -> aprovado
public class GatewayPagamentoMock : IGatewayPagamento
{
    public const string TokenRecusado = "tok_recusado";
    public const string TokenIndisponivel = "tok_indisponivel";
    public const string TokenLento = "tok_lento";

    public async Task<RespostaGateway> ProcessarAsync(SolicitacaoPagamento solicitacao, CancellationToken cancellationToken)
    {
        // simula o tempo de rede
        await Task.Delay(200, cancellationToken);

        switch (solicitacao.TokenPagamento)
        {
            case TokenIndisponivel:
                throw new GatewayIndisponivelException("Gateway de pagamento indisponível");

            case TokenLento:
                await Task.Delay(TimeSpan.FromSeconds(30), cancellationToken);
                break;

            case TokenRecusado:
                return new RespostaGateway(false, "Pagamento recusado pela operadora", GerarCodigo());
        }

        var mensagem = solicitacao.Forma == FormaPagamento.PIX ? "PIX confirmado" : "Pagamento aprovado";
        return new RespostaGateway(true, mensagem, GerarCodigo());
    }

    private static string GerarCodigo() => $"MOCK-{Guid.NewGuid():N}"[..21].ToUpperInvariant();
}
