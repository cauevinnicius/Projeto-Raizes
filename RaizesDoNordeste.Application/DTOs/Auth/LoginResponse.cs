namespace RaizesDoNordeste.Application.DTOs.Auth;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;

    public int ExpiresIn { get; set; }

    public UserDto Usuario { get; set; } = new();
}

public class UserDto
{
    public string Id { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? FullName { get; set; }

    public List<string> Roles { get; set; } = new();
}
