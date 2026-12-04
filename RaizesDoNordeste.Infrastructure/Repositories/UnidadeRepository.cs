using Microsoft.EntityFrameworkCore;
using RaizesDoNordeste.Domain.Entities;
using RaizesDoNordeste.Domain.Interfaces;
using RaizesDoNordeste.Infrastructure.Data;

namespace RaizesDoNordeste.Infrastructure.Repositories;

public class UnidadeRepository : IUnidadeRepository
{
    private readonly RaizesDbContext _context;

    public UnidadeRepository(RaizesDbContext context) => _context = context;

    public async Task<(IReadOnlyList<Unidade> Itens, int Total)> ListarAsync(int pagina, int limite, bool incluirInativas)
    {
        var query = _context.Unidades.AsNoTracking();
        if (!incluirInativas)
            query = query.Where(u => u.Ativa);

        var total = await query.CountAsync();
        var itens = await query
            .OrderBy(u => u.Nome)
            .Skip((pagina - 1) * limite)
            .Take(limite)
            .ToListAsync();

        return (itens, total);
    }

    public Task<Unidade?> ObterPorIdAsync(Guid id)
        => _context.Unidades.FirstOrDefaultAsync(u => u.Id == id);

    public Task<bool> NomeEmUsoAsync(string nome, Guid? ignorarId = null)
        => _context.Unidades.AnyAsync(u => u.Nome.ToLower() == nome.ToLower() && (ignorarId == null || u.Id != ignorarId));

    public async Task AdicionarAsync(Unidade unidade) => await _context.Unidades.AddAsync(unidade);

    public Task SalvarAlteracoesAsync() => _context.SaveChangesAsync();
}
