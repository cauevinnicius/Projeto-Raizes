using RaizesDoNordeste.Domain.Enums;

namespace RaizesDoNordeste.Domain.Entities;

/// <summary>
/// Representa um pedido realizado na rede
/// </summary>
public class Pedido : EntityBase
{
    public Guid UsuarioId { get; set; }
    public Guid UnidadeId { get; set; }
    public CanalPedido CanalPedido { get; set; }
    public StatusPedido StatusPedido { get; set; } = StatusPedido.Criado;
    public decimal ValorTotal { get; set; }
    public string Observacoes { get; set; } = string.Empty;

    // Relacionamentos
    public ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
    public Unidade? Unidade { get; set; }
    public Pagamento? Pagamento { get; set; }

    public Pedido() { }

    public Pedido(Guid usuarioId, Guid unidadeId, CanalPedido canalPedido, string observacoes = "")
    {
        UsuarioId = usuarioId;
        UnidadeId = unidadeId;
        CanalPedido = canalPedido;
        Observacoes = observacoes;
    }

    /// <summary>
    /// Calcula o valor total do pedido baseado nos itens
    /// </summary>
    public void CalcularValorTotal()
    {
        ValorTotal = Itens.Sum(i => i.SubTotal);
    }
}
