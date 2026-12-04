using Microsoft.EntityFrameworkCore;
using RaizesDoNordeste.Domain.Entities;
using RaizesDoNordeste.Domain.Interfaces;
using RaizesDoNordeste.Infrastructure.Data;

namespace RaizesDoNordeste.Infrastructure.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly RaizesDbContext _context;

    public ProdutoRepository(RaizesDbContext context) => _context = context;

    public async Task<(IReadOnlyList<Produto> Itens, int Total)> ListarPorUnidadeAsync(Guid unidadeId, int pagina, int limite, bool apenasAtivos)
    {
        var query = _context.Produtos
            .AsNoTracking()
            .Include(p => p.Estoques.Where(e => e.UnidadeId == unidadeId))
            .Where(p => p.UnidadeId == unidadeId);

        if (apenasAtivos)
            query = query.Where(p => p.Ativo);

        var total = await query.CountAsync();
        var itens = await query
            .OrderBy(p => p.Nome)
            .Skip((pagina - 1) * limite)
            .Take(limite)
            .ToListAsync();

        return (itens, total);
    }

    public Task<Produto?> ObterPorIdAsync(Guid id)
        => _context.Produtos
            .Include(p => p.Estoques)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<IReadOnlyList<Produto>> ObterPorIdsAsync(IEnumerable<Guid> ids)
    {
        var lista = ids.Distinct().ToList();
        return await _context.Produtos.Where(p => lista.Contains(p.Id)).ToListAsync();
    }

    public Task<bool> NomeEmUsoNaUnidadeAsync(Guid unidadeId, string nome, Guid? ignorarId = null)
        => _context.Produtos.AnyAsync(p =>
            p.UnidadeId == unidadeId &&
            p.Nome.ToLower() == nome.ToLower() &&
            (ignorarId == null || p.Id != ignorarId));

    public async Task AdicionarAsync(Produto produto, Estoque estoqueInicial)
    {
        await _context.Produtos.AddAsync(produto);
        await _context.Estoques.AddAsync(estoqueInicial);
    }

    public Task SalvarAlteracoesAsync() => _context.SaveChangesAsync();
}
