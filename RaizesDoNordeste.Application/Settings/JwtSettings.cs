namespace RaizesDoNordeste.Application.Settings;

public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Secret { get; set; } = string.Empty;

    public string Issuer { get; set; } = "RaizesDoNordeste.API";

    public string Audience { get; set; } = "RaizesDoNordeste.Clientes";

    public int ExpiracaoMinutos { get; set; } = 60;
}
