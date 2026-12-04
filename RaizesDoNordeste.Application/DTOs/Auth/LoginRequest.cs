namespace RaizesDoNordeste.Application.DTOs.Auth;

/// <summary>
/// Requisição para fazer login
/// </summary>
public class LoginRequest
{
    /// <summary>
    /// Email do usuário
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Senha do usuário
    /// </summary>
    public string Password { get; set; } = string.Empty;
}
