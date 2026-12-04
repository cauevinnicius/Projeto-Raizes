using Microsoft.AspNetCore.Mvc.ModelBinding;
using RaizesDoNordeste.Application.DTOs;

namespace RaizesDoNordeste.API.Extensions;

public static class ErroResponseFactory
{
    public static PadraoErroResponse Criar(HttpContext context, string error, string message, object? details = null)
        => new(error, message, context.Request.Path)
        {
            Details = details,
            RequestId = context.TraceIdentifier
        };

    public static Dictionary<string, string[]> DetalhesDeValidacao(ModelStateDictionary modelState)
    {
        var erros = modelState.Where(e => e.Value?.Errors.Count > 0).ToList();

        // se o JSON veio com erro, mostra só o campo com problema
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

    private static readonly Dictionary<string, string[]> ValoresAceitos = new(StringComparer.OrdinalIgnoreCase)
    {
        ["canalPedido"] = Enum.GetNames<Domain.Enums.CanalPedido>(),
        ["status"] = Enum.GetNames<Domain.Enums.StatusPedido>(),
        ["formato"] = Enum.GetNames<Domain.Enums.FormatoUnidade>(),
        ["formaPagamento"] = Enum.GetNames<Domain.Enums.FormaPagamento>()
    };

    public static string MensagemDeFormatoInvalido(string campo)
    {
        var nome = campo.TrimStart('$', '.').Split('.').Last();
        return ValoresAceitos.TryGetValue(nome, out var valores)
            ? $"Valor ausente ou inválido. Valores aceitos: {string.Join(", ", valores)}"
            : "Valor ausente ou em formato inválido";
    }
}
