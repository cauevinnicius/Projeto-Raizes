using RaizesDoNordeste.Domain.Entities;

namespace RaizesDoNordeste.Domain.Interfaces;

/// <summary>
/// Acesso a dados de unidades da rede.
/// </summary>
public interface IUnidadeRepository
{
    Task<(IReadOnlyList<Unidade> Itens, int Total)> ListarAsync(int pagina, int limite, bool incluirInativas);
    Task<Unidade?> ObterPorIdAsync(Guid id);
    Task<bool> NomeEmUsoAsync(string nome, Guid? ignorarId = null);
    Task AdicionarAsync(Unidade unidade);
    Task SalvarAlteracoesAsync();
}
