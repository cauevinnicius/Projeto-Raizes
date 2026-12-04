namespace RaizesDoNordeste.Application.Security;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Gerente = "Gerente";
    public const string Atendente = "Atendente";
    public const string Cliente = "Cliente";

    public static readonly string[] Todas = { Admin, Gerente, Atendente, Cliente };
}
