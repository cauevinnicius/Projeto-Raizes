using RaizesDoNordeste.Domain.Entities;

namespace RaizesDoNordeste.Domain.Interfaces;

public interface IPagamentoRepository
{
    Task<Pagamento?> ObterPorPedidoAsync(Guid pedidoId);
    Task AdicionarAsync(Pagamento pagamento);
}
