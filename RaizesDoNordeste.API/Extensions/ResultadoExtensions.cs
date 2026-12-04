using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.Application.Common;

namespace RaizesDoNordeste.API.Extensions;

/// <summary>
/// Converte falhas de negócio (Resultado) em respostas HTTP no formato de erro padronizado.
/// </summary>
public static class ResultadoExtensions
{
    public static IActionResult RespostaDeFalha<T>(this ControllerBase controller, Resultado<T> resultado)
    {
        var (status, erro) = resultado.Falha switch
        {
            TipoFalha.NaoEncontrado => (StatusCodes.Status404NotFound, "NotFoundError"),
            TipoFalha.Conflito => (StatusCodes.Status409Conflict, "ConflictError"),
            _ => (StatusCodes.Status400BadRequest, "ValidationError")
        };

        return controller.StatusCode(status, ErroResponseFactory.Criar(controller.HttpContext, erro, resultado.Mensagem));
    }
}
