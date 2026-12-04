using RaizesDoNordeste.Domain.Enums;

namespace RaizesDoNordeste.Domain.Entities;

/// <summary>
/// Representa um registro de pagamento de um pedido
/// </summary>
public class Pagamento : EntityBase
{
    public Guid PedidoId { get; set; }
    public StatusPagamento StatusPagamento { get; set; } = StatusPagamento.Pendente;
    public string Resultado { get; set; } = string.Empty;
    public decimal ValorProcessado { get; set; }

    // Relacionamentos
    public Pedido? Pedido { get; set; }

    public Pagamento() { }

    public Pagamento(Guid pedidoId, decimal valorProcessado)
    {
        PedidoId = pedidoId;
        ValorProcessado = valorProcessado;
    }
}
