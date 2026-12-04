using RaizesDoNordeste.Application.Security;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace RaizesDoNordeste.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Monta o usuário da operação a partir das claims do token JWT.
    /// </summary>
    public static UsuarioAtual ParaUsuarioAtual(this ClaimsPrincipal user)
    {
        var id = user.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? user.FindFirstValue(JwtRegisteredClaimNames.Sub)
                 ?? throw new InvalidOperationException("Token sem identificador de usuário");

        var roles = user.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        return new UsuarioAtual(id, roles);
    }
}
