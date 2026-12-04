using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Moq;
using RaizesDoNordeste.Application.DTOs.Auth;
using RaizesDoNordeste.Application.Services;
using RaizesDoNordeste.Application.Settings;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Xunit;

namespace RaizesDoNordeste.Tests.Services;

/// <summary>
/// Testes unitários para AuthService
/// </summary>
public class AuthServiceTests
{
    private readonly Mock<UserManager<IdentityUser>> _userManagerMock;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _userManagerMock = new Mock<UserManager<IdentityUser>>(
            new Mock<IUserStore<IdentityUser>>().Object,
            null!, null!, null!, null!, null!, null!, null!, null!);

        var jwtOptions = Options.Create(new JwtSettings
        {
            Secret = "minha-chave-secreta-super-longa-para-testes-de-autenticacao",
            Issuer = "RaizesDoNordeste.Testes",
            Audience = "RaizesDoNordeste.Testes",
            ExpiracaoMinutos = 60
        });

        _authService = new AuthService(_userManagerMock.Object, jwtOptions);
    }

    #region Register Tests

    [Fact]
    public async Task Register_ComDadosValidos_DeveCriarUsuarioComSucesso()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "novo@example.com",
            Password = "Senha123!",
            PasswordConfirm = "Senha123!",
            FullName = "Novo Usuário"
        };

        _userManagerMock.Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync((IdentityUser)null!);

        _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<IdentityUser>(), request.Password))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock.Setup(x => x.AddToRoleAsync(It.IsAny<IdentityUser>(), "Cliente"))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        var (sucesso, mensagem, userId) = await _authService.RegisterAsync(request);

        // Assert
        Assert.True(sucesso);
        Assert.NotNull(userId);
        Assert.Equal("Usuário registrado com sucesso", mensagem);
        _userManagerMock.Verify(x => x.CreateAsync(It.IsAny<IdentityUser>(), request.Password), Times.Once);
        _userManagerMock.Verify(x => x.AddToRoleAsync(It.IsAny<IdentityUser>(), "Cliente"), Times.Once);
    }

    [Fact]
    public async Task Register_ComEmailDuplicado_DeveRetornarErro()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "existente@example.com",
            Password = "Senha123!",
            PasswordConfirm = "Senha123!"
        };

        var usuarioExistente = new IdentityUser { Email = request.Email };
        _userManagerMock.Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync(usuarioExistente);

        // Act
        var (sucesso, mensagem, userId) = await _authService.RegisterAsync(request);

        // Assert
        Assert.False(sucesso);
        Assert.Null(userId);
        Assert.Equal("Email já registrado", mensagem);
        _userManagerMock.Verify(x => x.CreateAsync(It.IsAny<IdentityUser>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Register_ComSenhasNaoConfirmando_DeveRetornarErro()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "novo@example.com",
            Password = "Senha123!",
            PasswordConfirm = "SenhadiferEnte123!"
        };

        // Act
        var (sucesso, mensagem, userId) = await _authService.RegisterAsync(request);

        // Assert
        Assert.False(sucesso);
        Assert.Null(userId);
        Assert.Equal("Senhas não conferem", mensagem);
    }

    [Fact]
    public async Task Register_ComSenhaFragil_DeveRetornarErro()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "novo@example.com",
            Password = "123", // Muito curta
            PasswordConfirm = "123"
        };

        // Act
        var (sucesso, mensagem, userId) = await _authService.RegisterAsync(request);

        // Assert
        Assert.False(sucesso);
        Assert.Null(userId);
        Assert.Contains("mínimo 8 caracteres", mensagem);
    }

    [Fact]
    public async Task Register_ComEmailVazio_DeveRetornarErro()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "",
            Password = "Senha123!",
            PasswordConfirm = "Senha123!"
        };

        // Act
        var (sucesso, mensagem, userId) = await _authService.RegisterAsync(request);

        // Assert
        Assert.False(sucesso);
        Assert.Null(userId);
        Assert.Contains("obrigatório", mensagem);
    }

    #endregion

    #region Login Tests

    [Fact]
    public async Task Login_ComCredenciaisValidas_DeveRetornarToken()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "usuario@example.com",
            Password = "Senha123!"
        };

        var usuario = new IdentityUser 
        { 
            Id = "user-123",
            UserName = request.Email,
            Email = request.Email 
        };

        _userManagerMock.Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync(usuario);

        _userManagerMock.Setup(x => x.CheckPasswordAsync(usuario, request.Password))
            .ReturnsAsync(true);

        _userManagerMock.Setup(x => x.GetRolesAsync(usuario))
            .ReturnsAsync(new[] { "Cliente" });

        // Act
        var (sucesso, token, mensagem, usuarioDto) = await _authService.LoginAsync(request);

        // Assert
        Assert.True(sucesso);
        Assert.NotNull(token);
        Assert.NotEmpty(token);
        Assert.Equal("Login realizado com sucesso", mensagem);
        Assert.NotNull(usuarioDto);
        Assert.Equal("usuario@example.com", usuarioDto.Email);
        Assert.Contains("Cliente", usuarioDto.Roles);
    }

    [Fact]
    public async Task Login_ComCredenciaisInvalidas_DeveRetornarErro()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "inexistente@example.com",
            Password = "Senha123!"
        };

        _userManagerMock.Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync((IdentityUser)null!);

        // Act
        var (sucesso, token, mensagem, usuarioDto) = await _authService.LoginAsync(request);

        // Assert
        Assert.False(sucesso);
        Assert.Null(token);
        Assert.Null(usuarioDto);
        Assert.Equal("Credenciais inválidas", mensagem);
    }

    [Fact]
    public async Task Login_ComSenhaIncorreta_DeveRetornarErro()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "usuario@example.com",
            Password = "SenhaErrada123!"
        };

        var usuario = new IdentityUser 
        { 
            Id = "user-123",
            UserName = request.Email,
            Email = request.Email 
        };

        _userManagerMock.Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync(usuario);

        _userManagerMock.Setup(x => x.CheckPasswordAsync(usuario, request.Password))
            .ReturnsAsync(false);

        // Act
        var (sucesso, token, mensagem, usuarioDto) = await _authService.LoginAsync(request);

        // Assert
        Assert.False(sucesso);
        Assert.Null(token);
        Assert.Null(usuarioDto);
        Assert.Equal("Credenciais inválidas", mensagem);
    }

    [Fact]
    public async Task Login_ComDadosVazios_DeveRetornarErro()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "",
            Password = ""
        };

        // Act
        var (sucesso, token, mensagem, usuarioDto) = await _authService.LoginAsync(request);

        // Assert
        Assert.False(sucesso);
        Assert.Null(token);
        Assert.Null(usuarioDto);
        Assert.Contains("obrigatório", mensagem);
    }

    #endregion

    #region Token Generation Tests

    [Fact]
    public async Task Login_TokenGerado_DeveSerValido()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "usuario@example.com",
            Password = "Senha123!"
        };

        var usuario = new IdentityUser 
        { 
            Id = "user-123",
            UserName = request.Email,
            Email = request.Email 
        };

        _userManagerMock.Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync(usuario);

        _userManagerMock.Setup(x => x.CheckPasswordAsync(usuario, request.Password))
            .ReturnsAsync(true);

        _userManagerMock.Setup(x => x.GetRolesAsync(usuario))
            .ReturnsAsync(new[] { "Cliente" });

        // Act
        var (sucesso, token, mensagem, usuarioDto) = await _authService.LoginAsync(request);

        // Assert
        Assert.True(sucesso);
        Assert.NotNull(token);
        
        // Token deve ter 3 partes separadas por ponto
        var partes = token.Split('.');
        Assert.Equal(3, partes.Length);
        
        // Cada parte deve ser non-empty
        foreach (var parte in partes)
        {
            Assert.NotEmpty(parte);
        }
    }

    [Fact]
    public async Task Login_TokenGerado_DeveConterRolesIssuerEAudience()
    {
        // Arrange
        var request = new LoginRequest { Email = "gerente@example.com", Password = "Senha123!" };
        var usuario = new IdentityUser { Id = "user-456", UserName = request.Email, Email = request.Email };

        _userManagerMock.Setup(x => x.FindByEmailAsync(request.Email)).ReturnsAsync(usuario);
        _userManagerMock.Setup(x => x.CheckPasswordAsync(usuario, request.Password)).ReturnsAsync(true);
        _userManagerMock.Setup(x => x.GetRolesAsync(usuario)).ReturnsAsync(new[] { "Gerente", "Atendente" });

        // Act
        var (sucesso, token, _, _) = await _authService.LoginAsync(request);

        // Assert
        Assert.True(sucesso);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        var roles = jwt.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList();
        Assert.Contains("Gerente", roles);
        Assert.Contains("Atendente", roles);
        Assert.Equal("RaizesDoNordeste.Testes", jwt.Issuer);
        Assert.Contains("RaizesDoNordeste.Testes", jwt.Audiences);
        Assert.Equal("user-456", jwt.Subject);
    }

    #endregion
}
