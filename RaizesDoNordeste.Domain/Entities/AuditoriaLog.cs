namespace RaizesDoNordeste.Domain.Entities;

/// <summary>
/// Representa um registro de auditoria de ações sensíveis
/// </summary>
public class AuditoriaLog : EntityBase
{
    public Guid? UsuarioId { get; set; }
    public string Acao { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;

    public AuditoriaLog() { }

    public AuditoriaLog(string acao, string descricao, Guid? usuarioId = null, string ipAddress = "")
    {
        Acao = acao;
        Descricao = descricao;
        UsuarioId = usuarioId;
        IpAddress = ipAddress;
    }
}
