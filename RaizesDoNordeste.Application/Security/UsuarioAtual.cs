namespace RaizesDoNordeste.Application.Security;

public record UsuarioAtual(string Id, IReadOnlyCollection<string> Roles)
{
    public bool EhEquipe => Roles.Contains(Security.Roles.Admin)
                            || Roles.Contains(Security.Roles.Gerente)
                            || Roles.Contains(Security.Roles.Atendente);
}
