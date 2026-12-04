using Microsoft.EntityFrameworkCore;
using RaizesDoNordeste.Domain.Entities;
using RaizesDoNordeste.Domain.Interfaces;
using RaizesDoNordeste.Infrastructure.Data;

namespace RaizesDoNordeste.Infrastructure.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly RaizesDbContext _context;

    public PedidoRepository(RaizesDbContext context) => _context = context;

    public async Task AdicionarAsync(Pedido pedido) => await _context.Pedidos.AddAsync(pedido);

    public Task<Pedido?> ObterPorIdAsync(Guid id)
        => _context.Pedidos
            .Include(p => p.Unidade)
            .Include(p => p.Itens).ThenInclude(i => i.Produto)
            .Include(p => p.Pagamento)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<(IReadOnlyList<Pedido> Itens, int Total)> ListarAsync(PedidoFiltro filtro)
    {
        var query = _context.Pedidos.AsNoTracking();

        if (filtro.UsuarioId is not null) query = query.Where(p => p.UsuarioId == filtro.UsuarioId);
        if (filtro.UnidadeId is not null) query = query.Where(p => p.UnidadeId == filtro.UnidadeId);
        if (filtro.Canal is not null) query = query.Where(p => p.CanalPedido == filtro.Canal);
        if (filtro.Status is not null) query = query.Where(p => p.StatusPedido == filtro.Status);

        var total = await query.CountAsync();
        var itens = await query
            .Include(p => p.Unidade)
            .Include(p => p.Itens).ThenInclude(i => i.Produto)
            .OrderByDescending(p => p.DataCriacao)
            .Skip((filtro.Pagina - 1) * filtro.Limite)
            .Take(filtro.Limite)
            .AsSplitQuery()
            .ToListAsync();

        return (itens, total);
    }
}
