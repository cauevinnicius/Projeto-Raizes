using System.ComponentModel.DataAnnotations;

namespace RaizesDoNordeste.Application.Common;

/// <summary>
/// Parâmetros de paginação recebidos na query string (?page=1&amp;limit=10).
/// </summary>
public class PaginacaoQuery
{
    /// <summary>Número da página (inicia em 1)</summary>
    [Range(1, int.MaxValue, ErrorMessage = "page deve ser maior ou igual a 1")]
    public int Page { get; set; } = 1;

    /// <summary>Itens por página (1 a 100)</summary>
    [Range(1, 100, ErrorMessage = "limit deve estar entre 1 e 100")]
    public int Limit { get; set; } = 10;
}

/// <summary>
/// Resposta paginada padrão das listagens.
/// </summary>
public class PaginaResponse<T>
{
    public IReadOnlyList<T> Dados { get; init; } = Array.Empty<T>();
    public int Pagina { get; init; }
    public int Limite { get; init; }
    public int TotalItens { get; init; }
    public int TotalPaginas => Limite == 0 ? 0 : (int)Math.Ceiling(TotalItens / (double)Limite);

    public static PaginaResponse<T> Criar(IReadOnlyList<T> dados, int pagina, int limite, int total)
        => new() { Dados = dados, Pagina = pagina, Limite = limite, TotalItens = total };
}
