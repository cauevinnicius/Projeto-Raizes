namespace RaizesDoNordeste.Application.Settings;

/// <summary>
/// Configurações do token JWT (seção "Jwt" do appsettings).
/// </summary>
public class JwtSettings
{
    public const string SectionName = "Jwt";

    /// <summary>Chave simétrica de assinatura (mínimo 32 caracteres para HS256).</summary>
    public string Secret { get; set; } = string.Empty;

    /// <summary>Emissor do token.</summary>
    public string Issuer { get; set; } = "RaizesDoNordeste.API";

    /// <summary>Público-alvo do token.</summary>
    public string Audience { get; set; } = "RaizesDoNordeste.Clientes";

    /// <summary>Tempo de validade do token, em minutos.</summary>
    public int ExpiracaoMinutos { get; set; } = 60;
}
