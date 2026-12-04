using System.ComponentModel.DataAnnotations;

namespace RaizesDoNordeste.Application.DTOs.Produtos;

/// <summary>
/// Dados para cadastrar um produto no cardápio de uma unidade
/// </summary>
public class CriarProdutoRequest
{
    /// <example>Cuscuz com Carne de Sol</example>
    [Required(ErrorMessage = "Nome é obrigatório")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "Nome deve ter entre 2 e 255 caracteres")]
    public string Nome { get; set; } = string.Empty;

    /// <example>Cuscuz de milho com carne de sol desfiada e manteiga de garrafa</example>
    [StringLength(1000, ErrorMessage = "Descrição deve ter no máximo 1000 caracteres")]
    public string? Descricao { get; set; }

    /// <example>24.90</example>
    [Required(ErrorMessage = "Preço é obrigatório")]
    [Range(0.01, 99999.99, ErrorMessage = "Preço deve ser maior que zero")]
    public decimal? Preco { get; set; }

    /// <summary>Quantidade inicial em estoque na unidade</summary>
    /// <example>50</example>
    [Range(0, 100000, ErrorMessage = "Estoque inicial não pode ser negativo")]
    public int EstoqueInicial { get; set; }

    /// <summary>Quantidade mínima para alerta de reposição</summary>
    /// <example>10</example>
    [Range(0, 100000, ErrorMessage = "Estoque mínimo não pode ser negativo")]
    public int EstoqueMinimo { get; set; } = 10;
}

/// <summary>
/// Dados para atualizar um produto (preço, descrição, disponibilidade)
/// </summary>
public class AtualizarProdutoRequest
{
    /// <example>Cuscuz com Carne de Sol</example>
    [Required(ErrorMessage = "Nome é obrigatório")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "Nome deve ter entre 2 e 255 caracteres")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Descrição deve ter no máximo 1000 caracteres")]
    public string? Descricao { get; set; }

    /// <example>26.90</example>
    [Required(ErrorMessage = "Preço é obrigatório")]
    [Range(0.01, 99999.99, ErrorMessage = "Preço deve ser maior que zero")]
    public decimal? Preco { get; set; }

    /// <summary>Produto ativo no cardápio (ex.: false para itens sazonais fora de época)</summary>
    public bool Ativo { get; set; } = true;
}

/// <summary>
/// Item do cardápio de uma unidade, com disponibilidade calculada pelo estoque
/// </summary>
public class ProdutoResponse
{
    public Guid Id { get; set; }
    public Guid UnidadeId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public bool Ativo { get; set; }
    public int QuantidadeEmEstoque { get; set; }

    /// <summary>true quando o produto está ativo e há estoque na unidade</summary>
    public bool Disponivel { get; set; }
}
