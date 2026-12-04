using Microsoft.Extensions.DependencyInjection;
using RaizesDoNordeste.Domain.Interfaces;
using RaizesDoNordeste.Infrastructure.Data;
using RaizesDoNordeste.Infrastructure.Pagamentos;
using RaizesDoNordeste.Infrastructure.Repositories;

namespace RaizesDoNordeste.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddRepositorios(this IServiceCollection services)
    {
        services.AddScoped<IUnidadeRepository, UnidadeRepository>();
        services.AddScoped<IProdutoRepository, ProdutoRepository>();
        services.AddScoped<IPedidoRepository, PedidoRepository>();
        services.AddScoped<IEstoqueRepository, EstoqueRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IPagamentoRepository, PagamentoRepository>();
        services.AddScoped<IGatewayPagamento, GatewayPagamentoMock>();
        return services;
    }
}
