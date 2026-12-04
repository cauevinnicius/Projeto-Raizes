namespace RaizesDoNordeste.Domain.Interfaces;

public interface IEstoqueRepository
{
    Task<bool> TentarBaixarAsync(Guid unidadeId, Guid produtoId, int quantidade);

    Task DevolverAsync(Guid unidadeId, Guid produtoId, int quantidade);
}
