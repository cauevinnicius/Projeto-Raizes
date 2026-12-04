namespace RaizesDoNordeste.Domain.Entities;

/// <summary>
/// Representa um produto do cardápio de uma unidade
/// </summary>
public class Produto : EntityBase
{
    public Guid UnidadeId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public bool Ativo { get; set; } = true;

    // Relacionamentos
    public Unidade? Unidade { get; set; }
    public ICollection<Estoque> Estoques { get; set; } = new List<Estoque>();
    public ICollection<ItemPedido> ItensPedido { get; set; } = new List<ItemPedido>();

    public Produto() { }

    public Produto(Guid unidadeId, string nome, string descricao, decimal preco)
    {
        UnidadeId = unidadeId;
        Nome = nome;
        Descricao = descricao;
        Preco = preco;
    }
}
