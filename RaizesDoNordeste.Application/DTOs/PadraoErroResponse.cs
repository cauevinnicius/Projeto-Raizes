namespace RaizesDoNordeste.Application.DTOs;

public class PadraoErroResponse
{
    public string Error { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public object? Details { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public string Path { get; set; } = string.Empty;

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
