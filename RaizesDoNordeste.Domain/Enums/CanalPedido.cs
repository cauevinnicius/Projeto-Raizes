namespace RaizesDoNordeste.Domain.Enums;

/// <summary>
/// Canal de origem do pedido (multicanalidade). Obrigatório na criação do pedido.
/// </summary>
public enum CanalPedido
{
    /// <summary>Aplicativo móvel</summary>
    APP = 1,
    /// <summary>Totem de autoatendimento na loja</summary>
    TOTEM = 2,
    /// <summary>Atendimento no balcão</summary>
    BALCAO = 3,
    /// <summary>Pedido antecipado para retirada</summary>
    PICKUP = 4,
    /// <summary>Site</summary>
    WEB = 5
}
