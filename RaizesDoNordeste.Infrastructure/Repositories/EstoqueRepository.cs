using Microsoft.EntityFrameworkCore;
using RaizesDoNordeste.Domain.Interfaces;
using RaizesDoNordeste.Infrastructure.Data;

namespace RaizesDoNordeste.Infrastructure.Repositories;

public class EstoqueRepository : IEstoqueRepository
{
    private readonly RaizesDbContext _context;

    public EstoqueRepository(RaizesDbContext context) => _context = context;

    /// <summary>
    /// UPDATE condicional (WHERE Quantidade >= x): a verificação e a baixa acontecem no mesmo comando,
    /// evitando venda acima do estoque quando há pedidos simultâneos (horário de pico).
    /// </summary>
    public async Task<bool> TentarBaixarAsync(Guid unidadeId, Guid produtoId, int quantidade)
    {
        var agora = DateTime.UtcNow;
        var linhas = await _context.Estoques
            .Where(e => e.UnidadeId == unidadeId && e.ProdutoId == produtoId && e.Quantidade >= quantidade)
            .ExecuteUpdateAsync(s => s
                .SetProperty(e => e.Quantidade, e => e.Quantidade - quantidade)
                .SetProperty(e => e.DataAtualizacao, agora));

        return linhas == 1;
    }

    public async Task DevolverAsync(Guid unidadeId, Guid produtoId, int quantidade)
    {
        var agora = DateTime.UtcNow;
        await _context.Estoques
            .Where(e => e.UnidadeId == unidadeId && e.ProdutoId == produtoId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(e => e.Quantidade, e => e.Quantidade + quantidade)
                .SetProperty(e => e.DataAtualizacao, agora));
    }
}
