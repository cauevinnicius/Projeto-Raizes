using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.Application.DTOs;
using RaizesDoNordeste.Application.DTOs.Auth;
using RaizesDoNordeste.Application.Services;

namespace RaizesDoNordeste.API.Controllers;

/// <summary>
/// Controller para autenticação e autorização
/// </summary>
[ApiController]
[Route("api/[controller]")]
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

    /// <summary>
    /// Registrar novo usuário
    /// </summary>
    /// <remarks>
    /// Cria uma nova conta de usuário com email e senha.
    /// 
    /// Requisitos de senha:
    /// - Mínimo 8 caracteres
    /// - Deve conter letras maiúsculas e minúsculas
    /// - Deve conter números
    /// - Pode conter caracteres especiais
    /// </remarks>
    /// <param name="request">Dados de registro</param>
    /// <returns>Usuário criado com sucesso ou erro</returns>
    /// <response code="201">Usuário criado com sucesso</response>
    /// <response code="400">Dados inválidos (senha fraca, não conferem, etc)</response>
    /// <response code="409">Email já registrado</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        _logger.LogInformation("Tentativa de registro para email: {Email}", request.Email);

        // Validar modelo
        if (!ModelState.IsValid)
        {
            var erro = new PadraoErroResponse(
                "ValidationError",
                "Dados de registro inválidos",
                HttpContext.Request.Path)
            {
                Details = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
            };
            return BadRequest(erro);
        }

        // Registrar usuário
        var (sucesso, mensagem, userId) = await _authService.RegisterAsync(request);

        if (!sucesso)
        {
            var statusCode = mensagem.Contains("já registrado") ? StatusCodes.Status409Conflict : StatusCodes.Status400BadRequest;
            var tipoErro = mensagem.Contains("já registrado") ? "ConflictError" : "ValidationError";
            
            var erro = new PadraoErroResponse(
                tipoErro,
                mensagem,
                HttpContext.Request.Path)
            {
                RequestId = HttpContext.TraceIdentifier
            };
            
            return statusCode == StatusCodes.Status409Conflict 
                ? Conflict(erro) 
                : BadRequest(erro);
        }

        _logger.LogInformation("Usuário registrado com sucesso: {UserId}", userId);

        // Retornar usuário criado
        var usuario = new UserDto
        {
            Id = userId!,
            Email = request.Email,
            FullName = request.FullName,
            Roles = new List<string> { "Cliente" } // Role padrão
        };

        return CreatedAtAction(nameof(Register), new { userId }, usuario);
    }

    /// <summary>
    /// Fazer login com email e senha
    /// </summary>
    /// <remarks>
    /// Autentica um usuário e retorna um token JWT válido por 1 hora.
    /// 
    /// O token deve ser enviado em requisições subsequentes no header:
    /// ```
    /// Authorization: Bearer {token}
    /// ```
    /// </remarks>
    /// <param name="request">Credenciais de login</param>
    /// <returns>Token JWT e informações do usuário</returns>
    /// <response code="200">Login bem-sucedido com token JWT</response>
    /// <response code="400">Dados inválidos</response>
    /// <response code="401">Credenciais inválidas (email ou senha incorretos)</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        _logger.LogInformation("Tentativa de login para email: {Email}", request.Email);

        // Validar modelo
        if (!ModelState.IsValid)
        {
            var erro = new PadraoErroResponse(
                "ValidationError",
                "Dados de login inválidos",
                HttpContext.Request.Path)
            {
                Details = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
            };
            return BadRequest(erro);
        }

        // Realizar login
        var (sucesso, token, mensagem, usuario) = await _authService.LoginAsync(request);

        if (!sucesso)
        {
            var erro = new PadraoErroResponse(
                "UnauthorizedError",
                mensagem!,
                HttpContext.Request.Path)
            {
                RequestId = HttpContext.TraceIdentifier
            };
            
            _logger.LogWarning("Login falhou para email: {Email}. Motivo: {Motivo}", request.Email, mensagem);
            return Unauthorized(erro);
        }

        _logger.LogInformation("Login bem-sucedido para usuário: {UserId}", usuario?.Id);

        // Retornar token e dados do usuário
        var resposta = new LoginResponse
        {
            Token = token!,
            ExpiresIn = 3600, // 1 hora
            Usuario = usuario!
        };

        return Ok(resposta);
    }
}
