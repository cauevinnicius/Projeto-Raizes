namespace RaizesDoNordeste.Domain.Entities;

/// <summary>
/// Representa um registro de auditoria de ações sensíveis
/// </summary>
public class AuditoriaLog : EntityBase
{
    public string? UsuarioId { get; set; }
    public string Acao { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;

    public AuditoriaLog() { }

    public AuditoriaLog(string acao, string descricao, string? usuarioId = null, string ipAddress = "")
    {
        Acao = acao;
        Descricao = descricao;
        UsuarioId = usuarioId;
        IpAddress = ipAddress;
    }
}
