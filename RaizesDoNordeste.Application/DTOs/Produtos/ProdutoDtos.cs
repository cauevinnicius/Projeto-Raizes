using System.ComponentModel.DataAnnotations;

namespace RaizesDoNordeste.Application.DTOs.Produtos;

public class CriarProdutoRequest
{
    [Required(ErrorMessage = "Nome é obrigatório")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "Nome deve ter entre 2 e 255 caracteres")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Descrição deve ter no máximo 1000 caracteres")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "Preço é obrigatório")]
    [Range(0.01, 99999.99, ErrorMessage = "Preço deve ser maior que zero")]
    public decimal? Preco { get; set; }

    [Range(0, 100000, ErrorMessage = "Estoque inicial não pode ser negativo")]
    public int EstoqueInicial { get; set; }

    [Range(0, 100000, ErrorMessage = "Estoque mínimo não pode ser negativo")]
    public int EstoqueMinimo { get; set; } = 10;
}

public class AtualizarProdutoRequest
{
    [Required(ErrorMessage = "Nome é obrigatório")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "Nome deve ter entre 2 e 255 caracteres")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Descrição deve ter no máximo 1000 caracteres")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "Preço é obrigatório")]
    [Range(0.01, 99999.99, ErrorMessage = "Preço deve ser maior que zero")]
    public decimal? Preco { get; set; }

    public bool Ativo { get; set; } = true;
}

public class ProdutoResponse
{
    public Guid Id { get; set; }
    public Guid UnidadeId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public bool Ativo { get; set; }
    public int QuantidadeEmEstoque { get; set; }

    public bool Disponivel { get; set; }
}
