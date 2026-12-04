namespace RaizesDoNordeste.Application.DTOs.Auth;

/// <summary>
/// Resposta de autenticação bem-sucedida
/// </summary>
public class LoginResponse
{
    /// <summary>
    /// Token JWT para autenticação
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Tempo de expiração do token em segundos
    /// </summary>
    public int ExpiresIn { get; set; }

    /// <summary>
    /// Informações do usuário autenticado
    /// </summary>
    public UserDto Usuario { get; set; } = new();
}

/// <summary>
/// Dados básicos do usuário
/// </summary>
public class UserDto
{
    /// <summary>
    /// ID do usuário
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Email do usuário
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Nome completo
    /// </summary>
    public string? FullName { get; set; }

    /// <summary>
    /// Roles do usuário
    /// </summary>
    public List<string> Roles { get; set; } = new();
}
