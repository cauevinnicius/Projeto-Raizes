using System.ComponentModel.DataAnnotations;

namespace RaizesDoNordeste.Application.DTOs.Auth;

/// <summary>
/// Requisição para registrar novo usuário
/// </summary>
public class RegisterRequest
{
    /// <summary>
    /// Email do usuário (único)
    /// </summary>
    /// <example>cliente@raizes.com</example>
    [Required(ErrorMessage = "Email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email em formato inválido")]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Senha (mínimo 8 caracteres, com maiúscula, minúscula, número e caractere especial)
    /// </summary>
    /// <example>Senha@123</example>
    [Required(ErrorMessage = "Senha é obrigatória")]
    [MinLength(8, ErrorMessage = "Senha deve ter no mínimo 8 caracteres")]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Confirmação de senha
    /// </summary>
    /// <example>Senha@123</example>
    [Required(ErrorMessage = "Confirmação de senha é obrigatória")]
    public string PasswordConfirm { get; set; } = string.Empty;

    /// <summary>
    /// Nome do usuário (opcional)
    /// </summary>
    /// <example>Maria da Silva</example>
    [MaxLength(150)]
    public string? FullName { get; set; }
}
