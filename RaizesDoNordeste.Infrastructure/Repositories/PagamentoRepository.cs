using Microsoft.EntityFrameworkCore;
using RaizesDoNordeste.Domain.Entities;
using RaizesDoNordeste.Domain.Interfaces;
using RaizesDoNordeste.Infrastructure.Data;

namespace RaizesDoNordeste.Infrastructure.Repositories;

public class PagamentoRepository : IPagamentoRepository
{
    private readonly RaizesDbContext _context;

    public PagamentoRepository(RaizesDbContext context) => _context = context;

    public Task<Pagamento?> ObterPorPedidoAsync(Guid pedidoId)
        => _context.Pagamentos.FirstOrDefaultAsync(p => p.PedidoId == pedidoId);

    public async Task AdicionarAsync(Pagamento pagamento) => await _context.Pagamentos.AddAsync(pagamento);
}
