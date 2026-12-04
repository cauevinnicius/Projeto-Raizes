namespace RaizesDoNordeste.Application.Common;

public enum TipoFalha
{
    Nenhuma = 0,
    Validacao,      // 400
    NaoEncontrado,  // 404
    Conflito,       // 409
    ServicoIndisponivel // 503
}

public class Resultado<T>
{
    public bool Sucesso => Falha == TipoFalha.Nenhuma;
    public T? Valor { get; }
    public TipoFalha Falha { get; }
    public string Mensagem { get; }

    private Resultado(T? valor, TipoFalha falha, string mensagem)
    {
        Valor = valor;
        Falha = falha;
        Mensagem = mensagem;
    }

    public static Resultado<T> Ok(T valor) => new(valor, TipoFalha.Nenhuma, string.Empty);
    public static Resultado<T> NaoEncontrado(string mensagem) => new(default, TipoFalha.NaoEncontrado, mensagem);
    public static Resultado<T> Conflito(string mensagem) => new(default, TipoFalha.Conflito, mensagem);
    public static Resultado<T> Invalido(string mensagem) => new(default, TipoFalha.Validacao, mensagem);
    public static Resultado<T> Indisponivel(string mensagem) => new(default, TipoFalha.ServicoIndisponivel, mensagem);
}
