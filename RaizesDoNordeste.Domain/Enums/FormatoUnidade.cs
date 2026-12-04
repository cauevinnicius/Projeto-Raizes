namespace RaizesDoNordeste.Domain.Enums;

/// <summary>
/// Formato operacional da unidade. Define a capacidade de produção e,
/// consequentemente, quais produtos a unidade pode oferecer no cardápio.
/// </summary>
public enum FormatoUnidade
{
    /// <summary>Cozinha completa: produz todo o cardápio.</summary>
    CozinhaCompleta = 1,

    /// <summary>Formato reduzido (quiosque/express): cardápio limitado.</summary>
    Reduzido = 2
}
