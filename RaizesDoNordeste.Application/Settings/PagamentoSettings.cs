namespace RaizesDoNordeste.Application.Settings;

public class PagamentoSettings
{
    public const string SectionName = "Pagamento";

    // quanto tempo esperar o gateway responder
    public int TimeoutSegundos { get; set; } = 3;

    // quantas vezes tentar antes de desistir (falha de comunicação)
    public int MaxTentativas { get; set; } = 2;
}
