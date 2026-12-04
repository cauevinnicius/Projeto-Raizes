using RaizesDoNordeste.Domain.Enums;

namespace RaizesDoNordeste.Domain.Entities;

/// <summary>
/// Representa uma unidade/franquia da rede de lanchonetes
/// </summary>
public class Unidade : EntityBase
{
    public string Nome { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;

    /// <summary>Sigla do estado (UF). Permite consolidar vendas por região na matriz.</summary>
    public string Uf { get; set; } = string.Empty;

    public FormatoUnidade Formato { get; set; } = FormatoUnidade.CozinhaCompleta;

    /// <summary>Unidade inativa não recebe pedidos e não aparece no cardápio público.</summary>
    public bool Ativa { get; set; } = true;

    // Relacionamentos
    public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
    public ICollection<Estoque> Estoques { get; set; } = new List<Estoque>();
    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();

    public Unidade() { }

    public Unidade(string nome, string endereco, string telefone, string uf, FormatoUnidade formato = FormatoUnidade.CozinhaCompleta)
    {
        Nome = nome;
        Endereco = endereco;
        Telefone = telefone;
        Uf = uf.ToUpperInvariant();
        Formato = formato;
    }
}
