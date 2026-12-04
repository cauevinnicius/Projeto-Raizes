using RaizesDoNordeste.Domain.Entities;

namespace RaizesDoNordeste.Domain.Interfaces;

public interface IProdutoRepository
{
    Task<(IReadOnlyList<Produto> Itens, int Total)> ListarPorUnidadeAsync(Guid unidadeId, int pagina, int limite, bool apenasAtivos);
    Task<Produto?> ObterPorIdAsync(Guid id);
    Task<IReadOnlyList<Produto>> ObterPorIdsAsync(IEnumerable<Guid> ids);
    Task<bool> NomeEmUsoNaUnidadeAsync(Guid unidadeId, string nome, Guid? ignorarId = null);
    Task AdicionarAsync(Produto produto, Estoque estoqueInicial);
    Task SalvarAlteracoesAsync();
}
