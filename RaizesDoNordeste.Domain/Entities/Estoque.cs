namespace RaizesDoNordeste.Domain.Entities;

/// <summary>
/// Representa o estoque de um produto em uma unidade
/// </summary>
public class Estoque : EntityBase
{
    public Guid UnidadeId { get; set; }
    public Guid ProdutoId { get; set; }
    public int Quantidade { get; set; }
    public int QuantidadeMinima { get; set; } = 10;

    // Relacionamentos
    public Unidade? Unidade { get; set; }
    public Produto? Produto { get; set; }

    public Estoque() { }

    public Estoque(Guid unidadeId, Guid produtoId, int quantidade, int quantidadeMinima = 10)
    {
        UnidadeId = unidadeId;
        ProdutoId = produtoId;
        Quantidade = quantidade;
        QuantidadeMinima = quantidadeMinima;
    }
}
