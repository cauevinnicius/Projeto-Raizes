namespace RaizesDoNordeste.Domain.Entities;

/// <summary>
/// Representa um item dentro de um pedido
/// </summary>
public class ItemPedido : EntityBase
{
    public Guid PedidoId { get; set; }
    public Guid ProdutoId { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Desconto { get; set; }

    // Relacionamentos
    public Pedido? Pedido { get; set; }
    public Produto? Produto { get; set; }

    /// <summary>
    /// Subtotal do item (quantidade * preço - desconto)
    /// </summary>
    public decimal SubTotal => (Quantidade * PrecoUnitario) - Desconto;

    public ItemPedido() { }

    public ItemPedido(Guid pedidoId, Guid produtoId, int quantidade, decimal precoUnitario, decimal desconto = 0)
    {
        PedidoId = pedidoId;
        ProdutoId = produtoId;
        Quantidade = quantidade;
        PrecoUnitario = precoUnitario;
        Desconto = desconto;
    }
}
