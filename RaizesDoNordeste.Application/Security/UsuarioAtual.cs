namespace RaizesDoNordeste.Application.Security;

/// <summary>
/// Identidade de quem executa a operação (extraída do token pela API).
/// </summary>
public record UsuarioAtual(string Id, IReadOnlyCollection<string> Roles)
{
    /// <summary>Equipe da rede (vê pedidos de todos os clientes).</summary>
    public bool EhEquipe => Roles.Contains(Security.Roles.Admin)
                            || Roles.Contains(Security.Roles.Gerente)
                            || Roles.Contains(Security.Roles.Atendente);
}
