using RaizesDoNordeste.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RaizesDoNordeste.Application.DTOs.Unidades;

public class UnidadeRequest
{
    [Required(ErrorMessage = "Nome é obrigatório")]
    [StringLength(255, MinimumLength = 3, ErrorMessage = "Nome deve ter entre 3 e 255 caracteres")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Endereço é obrigatório")]
    [StringLength(500, ErrorMessage = "Endereço deve ter no máximo 500 caracteres")]
    public string Endereco { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "Telefone deve ter no máximo 20 caracteres")]
    public string? Telefone { get; set; }

    [Required(ErrorMessage = "UF é obrigatória")]
    [RegularExpression("^[A-Za-z]{2}$", ErrorMessage = "UF deve conter 2 letras")]
    public string Uf { get; set; } = string.Empty;

    [Required(ErrorMessage = "Formato é obrigatório")]
    [EnumDataType(typeof(FormatoUnidade), ErrorMessage = "Formato inválido")]
    public FormatoUnidade? Formato { get; set; }

    public bool Ativa { get; set; } = true;
}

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
