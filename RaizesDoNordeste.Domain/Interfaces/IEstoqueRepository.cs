namespace RaizesDoNordeste.Domain.Interfaces;

/// <summary>
/// Movimentações de estoque por unidade.
/// </summary>
public interface IEstoqueRepository
{
    /// <summary>
    /// Baixa a quantidade de forma atômica, somente se houver saldo suficiente.
    /// Retorna false quando o estoque é insuficiente (nada é alterado).
    /// </summary>
    Task<bool> TentarBaixarAsync(Guid unidadeId, Guid produtoId, int quantidade);

    /// <summary>Devolve quantidade ao estoque (ex.: cancelamento, pagamento recusado).</summary>
    Task DevolverAsync(Guid unidadeId, Guid produtoId, int quantidade);
}
