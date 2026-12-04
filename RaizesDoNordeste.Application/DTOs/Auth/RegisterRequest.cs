using System.ComponentModel.DataAnnotations;

namespace RaizesDoNordeste.Application.DTOs.Auth;

public class RegisterRequest
{
    [Required(ErrorMessage = "Email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email em formato inválido")]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Senha é obrigatória")]
    [MinLength(8, ErrorMessage = "Senha deve ter no mínimo 8 caracteres")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirmação de senha é obrigatória")]
    public string PasswordConfirm { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? FullName { get; set; }
}
