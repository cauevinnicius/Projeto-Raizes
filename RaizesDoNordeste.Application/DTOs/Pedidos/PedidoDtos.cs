using RaizesDoNordeste.Application.Common;
using RaizesDoNordeste.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RaizesDoNordeste.Application.DTOs.Pedidos;

/// <summary>
/// Dados para criar um pedido
/// </summary>
public class CriarPedidoRequest
{
    /// <summary>Unidade onde o pedido será preparado</summary>
    [Required(ErrorMessage = "unidadeId é obrigatório")]
    public Guid? UnidadeId { get; set; }

    /// <summary>Canal de origem: APP, TOTEM, BALCAO, PICKUP ou WEB</summary>
    /// <example>APP</example>
    [Required(ErrorMessage = "canalPedido é obrigatório (APP, TOTEM, BALCAO, PICKUP ou WEB)")]
    [EnumDataType(typeof(CanalPedido), ErrorMessage = "canalPedido inválido (APP, TOTEM, BALCAO, PICKUP ou WEB)")]
    public CanalPedido? CanalPedido { get; set; }

    /// <example>Sem cebola</example>
    [StringLength(500, ErrorMessage = "Observações devem ter no máximo 500 caracteres")]
    public string? Observacoes { get; set; }

    /// <summary>Itens do pedido (1 a 30). O preço é obtido do cardápio, nunca do cliente.</summary>
    [Required(ErrorMessage = "itens é obrigatório")]
    [MinLength(1, ErrorMessage = "O pedido deve ter ao menos 1 item")]
    [MaxLength(30, ErrorMessage = "O pedido pode ter no máximo 30 itens")]
    public List<ItemPedidoRequest>? Itens { get; set; }
}

/// <summary>
/// Item solicitado no pedido
/// </summary>
public class ItemPedidoRequest
{
    [Required(ErrorMessage = "produtoId é obrigatório")]
    public Guid? ProdutoId { get; set; }

    /// <example>2</example>
    [Range(1, 50, ErrorMessage = "quantidade deve estar entre 1 e 50")]
    public int Quantidade { get; set; }
}

/// <summary>
/// Filtros da listagem de pedidos (?canalPedido=APP&amp;status=Pago&amp;unidadeId=...)
/// </summary>
public class PedidoFiltroQuery : PaginacaoQuery
{
    /// <summary>Filtra pelo canal de origem</summary>
    public CanalPedido? CanalPedido { get; set; }

    /// <summary>Filtra pelo status do pedido</summary>
    public StatusPedido? Status { get; set; }

    /// <summary>Filtra pela unidade</summary>
    public Guid? UnidadeId { get; set; }
}

/// <summary>
/// Pedido com seus itens
/// </summary>
public class PedidoResponse
{
    public Guid Id { get; set; }
    public string UsuarioId { get; set; } = string.Empty;
    public Guid UnidadeId { get; set; }
    public string UnidadeNome { get; set; } = string.Empty;
    public CanalPedido CanalPedido { get; set; }
    public StatusPedido StatusPedido { get; set; }
    public decimal ValorTotal { get; set; }
    public string Observacoes { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }
    public DateTime? DataAtualizacao { get; set; }
    public List<ItemPedidoResponse> Itens { get; set; } = new();
}

/// <summary>
/// Item do pedido com o preço praticado no momento da compra
/// </summary>
public class ItemPedidoResponse
{
    public Guid ProdutoId { get; set; }
    public string NomeProduto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Desconto { get; set; }
    public decimal Subtotal { get; set; }
}
