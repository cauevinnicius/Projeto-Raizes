using Microsoft.AspNetCore.Mvc.ModelBinding;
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

    /// <summary>
    /// Converte os erros de validação em { campo: [mensagens] }.
    /// Erros de conversão do JSON (ex.: texto em campo numérico, enum inexistente) são
    /// traduzidos para uma mensagem amigável, sem expor detalhes internos do framework.
    /// </summary>
    public static Dictionary<string, string[]> DetalhesDeValidacao(ModelStateDictionary modelState)
    {
        var erros = modelState.Where(e => e.Value?.Errors.Count > 0).ToList();

        // Se o JSON não pôde ser lido, o "corpo obrigatório" é consequência: mostra só a causa.
        var errosDeJson = erros.Where(e => e.Key.StartsWith('$')).ToList();
        if (errosDeJson.Count > 0)
        {
            return errosDeJson.ToDictionary(
                e => e.Key == "$" ? "body" : e.Key.TrimStart('$', '.'),
                e => new[] { MensagemDeFormatoInvalido(e.Key) });
        }

        return erros.ToDictionary(
            e => string.IsNullOrEmpty(e.Key) ? "body" : e.Key,
            e => e.Value!.Errors
                .Select(x => string.IsNullOrEmpty(x.ErrorMessage) ? "Valor inválido" : x.ErrorMessage)
                .Select(msg => msg.StartsWith("O valor") && ValoresAceitos.TryGetValue(e.Key, out var valores)
                    ? $"{msg}. Valores aceitos: {string.Join(", ", valores)}"
                    : msg)
                .ToArray());
    }

    /// <summary>Valores aceitos dos campos enumerados, para orientar o consumidor da API.</summary>
    private static readonly Dictionary<string, string[]> ValoresAceitos = new(StringComparer.OrdinalIgnoreCase)
    {
        ["canalPedido"] = Enum.GetNames<Domain.Enums.CanalPedido>(),
        ["status"] = Enum.GetNames<Domain.Enums.StatusPedido>(),
        ["formato"] = Enum.GetNames<Domain.Enums.FormatoUnidade>()
    };

    public static string MensagemDeFormatoInvalido(string campo)
    {
        var nome = campo.TrimStart('$', '.').Split('.').Last();
        return ValoresAceitos.TryGetValue(nome, out var valores)
            ? $"Valor ausente ou inválido. Valores aceitos: {string.Join(", ", valores)}"
            : "Valor ausente ou em formato inválido";
    }
}
