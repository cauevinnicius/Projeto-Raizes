using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace RaizesDoNordeste.Infrastructure.Data;

/// <summary>
/// Serviço para popular dados iniciais no banco (roles, etc)
/// </summary>
public static class SeedData
{
    /// <summary>
    /// Popula roles padrão da aplicação
    /// </summary>
    public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        string[] roles = { "Admin", "Gerente", "Atendente", "Cliente" };

        foreach (var roleName in roles)
        {
            var roleExists = await roleManager.RoleExistsAsync(roleName);
            if (!roleExists)
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }
    }

    /// <summary>
    /// Cria usuários de teste por perfil a partir da seção "Seed:Usuarios" da configuração.
    /// Fora de Development a seção fica vazia e nenhum usuário é criado.
    /// </summary>
    public static async Task SeedUsuariosAsync(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var item in configuration.GetSection("Seed:Usuarios").GetChildren())
        {
            var email = item["Email"];
            var senha = item["Senha"];
            var role = item["Role"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha) || string.IsNullOrWhiteSpace(role))
                continue;

            if (await userManager.FindByEmailAsync(email) != null)
                continue;

            var usuario = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var resultado = await userManager.CreateAsync(usuario, senha);
            if (resultado.Succeeded)
                await userManager.AddToRoleAsync(usuario, role);
        }
    }

    /// <summary>
    /// Popula dados iniciais de teste (unidades, produtos, etc)
    /// </summary>
    public static async Task SeedInitialDataAsync(RaizesDbContext context)
    {
        // Verificar se já existem dados
        if (context.Unidades.Any())
            return;

        // Criar unidades de teste
        var unidades = new[]
        {
            new Domain.Entities.Unidade("Fortaleza Centro", "Rua Principal, 123", "(85) 1234-5678", "CE"),
            new Domain.Entities.Unidade("Recife Boa Viagem", "Av. Boa Viagem, 456", "(81) 2345-6789", "PE"),
            new Domain.Entities.Unidade("Salvador Barra", "Av. Barra, 789", "(71) 3456-7890", "BA",
                Domain.Enums.FormatoUnidade.Reduzido)
        };

        await context.Unidades.AddRangeAsync(unidades);
        await context.SaveChangesAsync();

        // Criar produtos para cada unidade
        var produtos = new List<Domain.Entities.Produto>();

        foreach (var unidade in unidades)
        {
            produtos.Add(new Domain.Entities.Produto(unidade.Id, "Pastel de Queijo", "Pastel tradicional com queijo derretido", 12.00m));
            produtos.Add(new Domain.Entities.Produto(unidade.Id, "Caldo de Cana", "Caldo de cana gelado", 8.00m));
            produtos.Add(new Domain.Entities.Produto(unidade.Id, "Broa de Milho", "Broa caseira", 15.00m));
            produtos.Add(new Domain.Entities.Produto(unidade.Id, "Bolo de Fubá", "Bolo cremoso de fubá", 18.00m));
            produtos.Add(new Domain.Entities.Produto(unidade.Id, "Tapioca", "Tapioca com coco", 10.00m));
        }

        await context.Produtos.AddRangeAsync(produtos);
        await context.SaveChangesAsync();

        // Criar estoque para cada produto por unidade
        var estoques = new List<Domain.Entities.Estoque>();

        foreach (var produto in produtos)
        {
            estoques.Add(new Domain.Entities.Estoque(produto.UnidadeId, produto.Id, 100, 10));
        }

        await context.Estoques.AddRangeAsync(estoques);
        await context.SaveChangesAsync();
    }
}
