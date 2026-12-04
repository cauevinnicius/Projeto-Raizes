using RaizesDoNordeste.Domain.Enums;

namespace RaizesDoNordeste.Domain.Entities;

public class Pedido : EntityBase
{
    public string UsuarioId { get; set; } = string.Empty;
    public Guid UnidadeId { get; set; }
    public CanalPedido CanalPedido { get; set; }
    public StatusPedido StatusPedido { get; set; } = StatusPedido.AguardandoPagamento;
    public decimal ValorTotal { get; set; }
    public string Observacoes { get; set; } = string.Empty;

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

    public void AdicionarItem(Produto produto, int quantidade)
    {
        Itens.Add(new ItemPedido(Id, produto.Id, quantidade, produto.Preco) { Produto = produto });
        CalcularValorTotal();
    }

    public void CalcularValorTotal()
    {
        ValorTotal = Itens.Sum(i => i.SubTotal);
    }

    public bool AguardandoPagamento => StatusPedido == StatusPedido.AguardandoPagamento;

    public void MarcarComoPago()
    {
        StatusPedido = StatusPedido.Pago;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void MarcarPagamentoRecusado()
    {
        StatusPedido = StatusPedido.PagamentoRecusado;
        DataAtualizacao = DateTime.UtcNow;
    }
}
