using RaizesDoNordeste.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RaizesDoNordeste.Application.DTOs.Unidades;

/// <summary>
/// Dados para criar ou atualizar uma unidade
/// </summary>
public class UnidadeRequest
{
    /// <example>Natal Ponta Negra</example>
    [Required(ErrorMessage = "Nome é obrigatório")]
    [StringLength(255, MinimumLength = 3, ErrorMessage = "Nome deve ter entre 3 e 255 caracteres")]
    public string Nome { get; set; } = string.Empty;

    /// <example>Av. Engenheiro Roberto Freire, 1000</example>
    [Required(ErrorMessage = "Endereço é obrigatório")]
    [StringLength(500, ErrorMessage = "Endereço deve ter no máximo 500 caracteres")]
    public string Endereco { get; set; } = string.Empty;

    /// <example>(84) 3333-4444</example>
    [StringLength(20, ErrorMessage = "Telefone deve ter no máximo 20 caracteres")]
    public string? Telefone { get; set; }

    /// <summary>Sigla do estado</summary>
    /// <example>RN</example>
    [Required(ErrorMessage = "UF é obrigatória")]
    [RegularExpression("^[A-Za-z]{2}$", ErrorMessage = "UF deve conter 2 letras")]
    public string Uf { get; set; } = string.Empty;

    /// <summary>CozinhaCompleta ou Reduzido</summary>
    /// <example>CozinhaCompleta</example>
    [Required(ErrorMessage = "Formato é obrigatório")]
    [EnumDataType(typeof(FormatoUnidade), ErrorMessage = "Formato inválido")]
    public FormatoUnidade? Formato { get; set; }

    /// <summary>Unidade ativa (padrão: true)</summary>
    public bool Ativa { get; set; } = true;
}

/// <summary>
/// Dados de uma unidade
/// </summary>
public class UnidadeResponse
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Uf { get; set; } = string.Empty;
    public FormatoUnidade Formato { get; set; }
    public bool Ativa { get; set; }
}
