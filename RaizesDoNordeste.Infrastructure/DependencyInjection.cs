using Microsoft.Extensions.DependencyInjection;
using RaizesDoNordeste.Domain.Interfaces;
using RaizesDoNordeste.Infrastructure.Repositories;

namespace RaizesDoNordeste.Infrastructure;

/// <summary>
/// Registro dos serviços da camada de infraestrutura.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddRepositorios(this IServiceCollection services)
    {
        services.AddScoped<IUnidadeRepository, UnidadeRepository>();
        services.AddScoped<IProdutoRepository, ProdutoRepository>();
        return services;
    }
}
