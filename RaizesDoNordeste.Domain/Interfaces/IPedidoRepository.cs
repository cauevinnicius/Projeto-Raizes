using RaizesDoNordeste.Domain.Entities;
using RaizesDoNordeste.Domain.Enums;

namespace RaizesDoNordeste.Domain.Interfaces;

public record PedidoFiltro(
    int Pagina,
    int Limite,
    string? UsuarioId = null,
    Guid? UnidadeId = null,
    CanalPedido? Canal = null,
    StatusPedido? Status = null);

public interface IPedidoRepository
{
    Task AdicionarAsync(Pedido pedido);
    Task<Pedido?> ObterPorIdAsync(Guid id);
    Task<(IReadOnlyList<Pedido> Itens, int Total)> ListarAsync(PedidoFiltro filtro);
}
