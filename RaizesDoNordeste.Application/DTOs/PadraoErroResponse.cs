namespace RaizesDoNordeste.Application.DTOs;

/// <summary>
/// Resposta padronizada para erros em todos os endpoints
/// </summary>
public class PadraoErroResponse
{
    /// <summary>
    /// Tipo de erro
    /// </summary>
    public string Error { get; set; } = string.Empty;

    /// <summary>
    /// Mensagem de erro legível
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Detalhes adicionais (array ou objeto)
    /// </summary>
    public object? Details { get; set; }

    /// <summary>
    /// Timestamp do erro
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Caminho da requisição que causou o erro
    /// </summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>
    /// ID único da requisição (para rastreamento)
    /// </summary>
    public string? RequestId { get; set; }

    public PadraoErroResponse() { }

    public PadraoErroResponse(string error, string message, string path)
    {
        Error = error;
        Message = message;
        Path = path;
        Timestamp = DateTime.UtcNow;
    }
}
