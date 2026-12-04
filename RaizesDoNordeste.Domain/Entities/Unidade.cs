namespace RaizesDoNordeste.Domain.Entities;

/// <summary>
/// Representa uma unidade/franquia da rede de lanchonetes
/// </summary>
public class Unidade : EntityBase
{
    public string Nome { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;

    // Relacionamentos
    public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
    public ICollection<Estoque> Estoques { get; set; } = new List<Estoque>();
    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();

    public Unidade() { }

    public Unidade(string nome, string endereco, string telefone)
    {
        Nome = nome;
        Endereco = endereco;
        Telefone = telefone;
    }
}
