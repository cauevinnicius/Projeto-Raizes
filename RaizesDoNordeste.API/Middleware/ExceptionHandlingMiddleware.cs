using RaizesDoNordeste.API.Extensions;

namespace RaizesDoNordeste.API.Middleware;

/// <summary>
/// Captura exceções não tratadas e devolve o erro padronizado (500),
/// sem expor detalhes internos (stack trace) ao cliente.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro não tratado. RequestId: {RequestId}", context.TraceIdentifier);

            if (context.Response.HasStarted)
                throw;

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(ErroResponseFactory.Criar(
                context, "InternalServerError", "Ocorreu um erro inesperado. Tente novamente mais tarde."));
        }
    }
}
