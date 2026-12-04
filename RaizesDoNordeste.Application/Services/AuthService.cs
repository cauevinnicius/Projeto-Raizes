using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RaizesDoNordeste.Application.DTOs.Auth;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RaizesDoNordeste.Application.Services;

/// <summary>
/// Serviço de autenticação e autorização
/// </summary>
public class AuthService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IConfiguration _configuration;

    public AuthService(UserManager<IdentityUser> userManager, IConfiguration configuration)
    {
        _userManager = userManager;
        _configuration = configuration;
    }

    /// <summary>
    /// Registra um novo usuário
    /// </summary>
    public async Task<(bool Success, string Message, string? UserId)> RegisterAsync(RegisterRequest request)
    {
        // Validações
        if (string.IsNullOrWhiteSpace(request.Email))
            return (false, "Email é obrigatório", null);

        if (string.IsNullOrWhiteSpace(request.Password))
            return (false, "Senha é obrigatória", null);

        if (request.Password != request.PasswordConfirm)
            return (false, "Senhas não conferem", null);

        if (request.Password.Length < 8)
            return (false, "Senha deve ter no mínimo 8 caracteres", null);

        // Verificar se email já existe
        var usuarioExistente = await _userManager.FindByEmailAsync(request.Email);
        if (usuarioExistente != null)
            return (false, "Email já registrado", null);

        // Criar novo usuário
        var novoUsuario = new IdentityUser
        {
            UserName = request.Email,
            Email = request.Email,
            EmailConfirmed = true // Simulando confirmação automática
        };

        var resultado = await _userManager.CreateAsync(novoUsuario, request.Password);

        if (!resultado.Succeeded)
        {
            var erros = string.Join(", ", resultado.Errors.Select(e => e.Description));
            return (false, $"Erro ao criar usuário: {erros}", null);
        }

        // Atribuir role padrão "Cliente"
        await _userManager.AddToRoleAsync(novoUsuario, "Cliente");

        return (true, "Usuário registrado com sucesso", novoUsuario.Id);
    }

    /// <summary>
    /// Realiza login e retorna token JWT
    /// </summary>
    public async Task<(bool Success, string? Token, string? Message, UserDto? Usuario)> LoginAsync(LoginRequest request)
    {
        // Validações
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return (false, null, "Email e senha são obrigatórios", null);

        // Buscar usuário por email
        var usuario = await _userManager.FindByEmailAsync(request.Email);
        if (usuario == null)
            return (false, null, "Credenciais inválidas", null);

        // Verificar senha
        var senhaValida = await _userManager.CheckPasswordAsync(usuario, request.Password);
        if (!senhaValida)
            return (false, null, "Credenciais inválidas", null);

        // Gerar token JWT
        var token = GerarTokenJwt(usuario);
        
        // Obter roles do usuário
        var roles = await _userManager.GetRolesAsync(usuario);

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
    /// Gera um token JWT válido
    /// </summary>
    private string GerarTokenJwt(IdentityUser usuario)
    {
        var jwtSecret = _configuration["JwtSecret"] 
            ?? throw new InvalidOperationException("JwtSecret não configurado");

        var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSecret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id),
            new(JwtRegisteredClaimNames.Email, usuario.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: null,
            audience: null,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
