namespace RaizesDoNordeste.Domain.Enums;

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
