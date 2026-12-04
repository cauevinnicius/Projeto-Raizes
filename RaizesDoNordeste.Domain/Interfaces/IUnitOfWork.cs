namespace RaizesDoNordeste.Domain.Interfaces;

/// <summary>
/// Controla a transação de operações que envolvem mais de um agregado
/// (ex.: criar pedido + baixar estoque devem ocorrer juntos ou não ocorrer).
/// </summary>
public interface IUnitOfWork
{
    Task IniciarTransacaoAsync();
    Task SalvarAlteracoesAsync();
    Task ConfirmarTransacaoAsync();
    Task DesfazerTransacaoAsync();
}
