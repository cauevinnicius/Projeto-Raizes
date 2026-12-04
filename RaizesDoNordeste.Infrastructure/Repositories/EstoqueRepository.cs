using Microsoft.EntityFrameworkCore;
using RaizesDoNordeste.Domain.Interfaces;
using RaizesDoNordeste.Infrastructure.Data;

namespace RaizesDoNordeste.Infrastructure.Repositories;

public class EstoqueRepository : IEstoqueRepository
{
    private readonly RaizesDbContext _context;

    public EstoqueRepository(RaizesDbContext context) => _context = context;

    // confere o saldo e baixa no mesmo UPDATE, assim dois pedidos ao mesmo tempo
    // não conseguem vender o mesmo item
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
