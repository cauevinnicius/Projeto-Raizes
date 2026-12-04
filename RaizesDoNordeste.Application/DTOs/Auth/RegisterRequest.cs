namespace RaizesDoNordeste.Application.DTOs.Auth;

/// <summary>
/// Requisição para registrar novo usuário
/// </summary>
public class RegisterRequest
{
    /// <summary>
    /// Email do usuário (único)
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Senha (mínimo 8 caracteres, precisa de maiúscula, minúscula, número e caractere especial)
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Confirmação de senha
    /// </summary>
    public string PasswordConfirm { get; set; } = string.Empty;

    /// <summary>
    /// Nome do usuário (opcional)
    /// </summary>
    public string? FullName { get; set; }
}
