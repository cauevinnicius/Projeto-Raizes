namespace RaizesDoNordeste.Domain.Exceptions;

public class GatewayIndisponivelException : Exception
{
    public GatewayIndisponivelException(string mensagem) : base(mensagem) { }
}
