namespace RaizesDoNordeste.Domain.Interfaces;

public interface IUnitOfWork
{
    Task IniciarTransacaoAsync();
    Task SalvarAlteracoesAsync();
    Task ConfirmarTransacaoAsync();
    Task DesfazerTransacaoAsync();
}
