using Microsoft.EntityFrameworkCore.Storage;
using RaizesDoNordeste.Domain.Interfaces;

namespace RaizesDoNordeste.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork, IAsyncDisposable
{
    private readonly RaizesDbContext _context;
    private IDbContextTransaction? _transacao;

    public UnitOfWork(RaizesDbContext context) => _context = context;

    public async Task IniciarTransacaoAsync()
        => _transacao ??= await _context.Database.BeginTransactionAsync();

    public Task SalvarAlteracoesAsync() => _context.SaveChangesAsync();

    public async Task ConfirmarTransacaoAsync()
    {
        if (_transacao is null) return;
        await _transacao.CommitAsync();
        await _transacao.DisposeAsync();
        _transacao = null;
    }

    public async Task DesfazerTransacaoAsync()
    {
        if (_transacao is null) return;
        await _transacao.RollbackAsync();
        await _transacao.DisposeAsync();
        _transacao = null;
        _context.ChangeTracker.Clear();
    }

    public async ValueTask DisposeAsync()
    {
        if (_transacao is not null)
            await _transacao.DisposeAsync();
    }
}
