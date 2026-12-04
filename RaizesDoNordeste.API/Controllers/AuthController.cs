using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.API.Extensions;
using RaizesDoNordeste.Application.DTOs;
using RaizesDoNordeste.Application.DTOs.Auth;
using RaizesDoNordeste.Application.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace RaizesDoNordeste.API.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(AuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [EndpointSummary("Cadastrar usuário")]
    [EndpointDescription("Cria a conta com o perfil Cliente. Senha: mínimo 8 caracteres, com maiúscula, minúscula, número e símbolo.")]
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var (sucesso, mensagem, userId) = await _authService.RegisterAsync(request);

        if (!sucesso)
        {
            if (mensagem == "Email já registrado")
                return Conflict(ErroResponseFactory.Criar(HttpContext, "ConflictError", mensagem));

            return BadRequest(ErroResponseFactory.Criar(HttpContext, "ValidationError", mensagem));
        }

        _logger.LogInformation("Usuário registrado: {UserId}", userId);

        var usuario = new UserDto
        {
            Id = userId!,
            Email = request.Email,
            FullName = request.FullName,
            Roles = new List<string> { Application.Security.Roles.Cliente }
        };

        return StatusCode(StatusCodes.Status201Created, usuario);
    }

    [EndpointSummary("Login")]
    [EndpointDescription("Retorna o token JWT. No Swagger, clique em Authorize e cole só o token.")]
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var (sucesso, token, mensagem, usuario) = await _authService.LoginAsync(request);

        if (!sucesso)
        {
            // não grava o e-mail no log (LGPD)
            _logger.LogWarning("Falha de login. RequestId: {RequestId}", HttpContext.TraceIdentifier);
            return Unauthorized(ErroResponseFactory.Criar(HttpContext, "UnauthorizedError", mensagem!));
        }

        _logger.LogInformation("Login bem-sucedido: {UserId}", usuario!.Id);

        return Ok(new LoginResponse
        {
            Token = token!,
            ExpiresIn = _authService.ExpiracaoEmSegundos,
            Usuario = usuario
        });
    }

    [EndpointSummary("Dados do usuário logado")]
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status401Unauthorized)]
    public IActionResult Me()
    {
        return Ok(new UserDto
        {
            Id = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? string.Empty,
            Email = User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue(JwtRegisteredClaimNames.Email) ?? string.Empty,
            Roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList()
        });
    }
}
