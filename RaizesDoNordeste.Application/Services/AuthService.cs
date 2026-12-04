using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RaizesDoNordeste.Application.DTOs.Auth;
using RaizesDoNordeste.Application.Security;
using RaizesDoNordeste.Application.Settings;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RaizesDoNordeste.Application.Services;

/// <summary>
/// Serviço de autenticação: cadastro de usuários e emissão de token JWT.
/// </summary>
public class AuthService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly JwtSettings _jwt;

    public AuthService(UserManager<IdentityUser> userManager, IOptions<JwtSettings> jwtOptions)
    {
        _userManager = userManager;
        _jwt = jwtOptions.Value;
    }

    /// <summary>
    /// Registra um novo usuário com o perfil padrão "Cliente".
    /// </summary>
    public async Task<(bool Success, string Message, string? UserId)> RegisterAsync(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return (false, "Email é obrigatório", null);

        if (string.IsNullOrWhiteSpace(request.Password))
            return (false, "Senha é obrigatória", null);

        if (request.Password != request.PasswordConfirm)
            return (false, "Senhas não conferem", null);

        if (request.Password.Length < 8)
            return (false, "Senha deve ter no mínimo 8 caracteres", null);

        var usuarioExistente = await _userManager.FindByEmailAsync(request.Email);
        if (usuarioExistente != null)
            return (false, "Email já registrado", null);

        var novoUsuario = new IdentityUser
        {
            UserName = request.Email,
            Email = request.Email,
            EmailConfirmed = true // confirmação de e-mail fora do escopo do MVP
        };

        // O Identity armazena apenas o hash da senha (PBKDF2), nunca o texto puro.
        var resultado = await _userManager.CreateAsync(novoUsuario, request.Password);
        if (!resultado.Succeeded)
        {
            var erros = string.Join(", ", resultado.Errors.Select(e => e.Description));
            return (false, $"Erro ao criar usuário: {erros}", null);
        }

        await _userManager.AddToRoleAsync(novoUsuario, Roles.Cliente);

        return (true, "Usuário registrado com sucesso", novoUsuario.Id);
    }

    /// <summary>
    /// Valida as credenciais e retorna um token JWT com os perfis do usuário.
    /// </summary>
    public async Task<(bool Success, string? Token, string? Message, UserDto? Usuario)> LoginAsync(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return (false, null, "Email e senha são obrigatórios", null);

        var usuario = await _userManager.FindByEmailAsync(request.Email);
        if (usuario == null)
            return (false, null, "Credenciais inválidas", null);

        var senhaValida = await _userManager.CheckPasswordAsync(usuario, request.Password);
        if (!senhaValida)
            return (false, null, "Credenciais inválidas", null);

        var roles = await _userManager.GetRolesAsync(usuario);
        var token = GerarTokenJwt(usuario, roles);

        var usuarioDto = new UserDto
        {
            Id = usuario.Id,
            Email = usuario.Email ?? string.Empty,
            FullName = usuario.UserName,
            Roles = roles.ToList()
        };

        return (true, token, "Login realizado com sucesso", usuarioDto);
    }

    /// <summary>
    /// Tempo de validade do token, em segundos.
    /// </summary>
    public int ExpiracaoEmSegundos => _jwt.ExpiracaoMinutos * 60;

    private string GerarTokenJwt(IdentityUser usuario, IEnumerable<string> roles)
    {
        if (string.IsNullOrWhiteSpace(_jwt.Secret))
            throw new InvalidOperationException("Jwt:Secret não configurado");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id),
            new(JwtRegisteredClaimNames.Email, usuario.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwt.ExpiracaoMinutos),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
