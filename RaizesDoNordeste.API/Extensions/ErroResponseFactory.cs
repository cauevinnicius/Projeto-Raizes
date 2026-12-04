using RaizesDoNordeste.Application.DTOs;

namespace RaizesDoNordeste.API.Extensions;

/// <summary>
/// Cria respostas de erro no formato padronizado da API.
/// </summary>
public static class ErroResponseFactory
{
    public static PadraoErroResponse Criar(HttpContext context, string error, string message, object? details = null)
        => new(error, message, context.Request.Path)
        {
            Details = details,
            RequestId = context.TraceIdentifier
        };
}
