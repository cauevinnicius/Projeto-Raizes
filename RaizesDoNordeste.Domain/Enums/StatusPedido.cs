namespace RaizesDoNordeste.Domain.Enums;

/// <summary>
/// Ciclo de vida do pedido.
/// AguardandoPagamento → Pago → EmPreparo → Pronto → Entregue;
/// PagamentoRecusado e Cancelado são estados finais alternativos.
/// </summary>
public enum StatusPedido
{
    AguardandoPagamento = 1,
    Pago = 2,
    EmPreparo = 3,
    Pronto = 4,
    Entregue = 5,
    Cancelado = 6,
    PagamentoRecusado = 7
}
