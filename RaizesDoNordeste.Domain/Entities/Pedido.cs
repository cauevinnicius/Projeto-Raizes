using RaizesDoNordeste.Domain.Enums;

namespace RaizesDoNordeste.Domain.Entities;

/// <summary>
/// Representa um pedido realizado na rede
/// </summary>
public class Pedido : EntityBase
{
    /// <summary>Usuário que registrou o pedido (Id do ASP.NET Identity).</summary>
    public string UsuarioId { get; set; } = string.Empty;
    public Guid UnidadeId { get; set; }
    public CanalPedido CanalPedido { get; set; }
    public StatusPedido StatusPedido { get; set; } = StatusPedido.AguardandoPagamento;
    public decimal ValorTotal { get; set; }
    public string Observacoes { get; set; } = string.Empty;

    // Relacionamentos
    public ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
    public Unidade? Unidade { get; set; }
    public Pagamento? Pagamento { get; set; }

    public Pedido() { }

    public Pedido(string usuarioId, Guid unidadeId, CanalPedido canalPedido, string observacoes = "")
    {
        UsuarioId = usuarioId;
        UnidadeId = unidadeId;
        CanalPedido = canalPedido;
        Observacoes = observacoes;
    }

    /// <summary>
    /// Adiciona um item usando o preço vigente do produto (o cliente não informa preço).
    /// </summary>
    public void AdicionarItem(Produto produto, int quantidade)
    {
        Itens.Add(new ItemPedido(Id, produto.Id, quantidade, produto.Preco) { Produto = produto });
        CalcularValorTotal();
    }

    /// <summary>
    /// Calcula o valor total do pedido baseado nos itens
    /// </summary>
    public void CalcularValorTotal()
    {
        ValorTotal = Itens.Sum(i => i.SubTotal);
    }
}
