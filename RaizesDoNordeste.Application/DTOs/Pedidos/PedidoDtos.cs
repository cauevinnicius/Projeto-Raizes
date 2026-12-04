using RaizesDoNordeste.Application.Common;
using RaizesDoNordeste.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RaizesDoNordeste.Application.DTOs.Pedidos;

public class CriarPedidoRequest
{
    [Required(ErrorMessage = "unidadeId é obrigatório")]
    public Guid? UnidadeId { get; set; }

    [Required(ErrorMessage = "canalPedido é obrigatório (APP, TOTEM, BALCAO, PICKUP ou WEB)")]
    [EnumDataType(typeof(CanalPedido), ErrorMessage = "canalPedido inválido (APP, TOTEM, BALCAO, PICKUP ou WEB)")]
    public CanalPedido? CanalPedido { get; set; }

    [StringLength(500, ErrorMessage = "Observações devem ter no máximo 500 caracteres")]
    public string? Observacoes { get; set; }

    [Required(ErrorMessage = "itens é obrigatório")]
    [MinLength(1, ErrorMessage = "O pedido deve ter ao menos 1 item")]
    [MaxLength(30, ErrorMessage = "O pedido pode ter no máximo 30 itens")]
    public List<ItemPedidoRequest>? Itens { get; set; }
}

public class ItemPedidoRequest
{
    [Required(ErrorMessage = "produtoId é obrigatório")]
    public Guid? ProdutoId { get; set; }

    [Range(1, 50, ErrorMessage = "quantidade deve estar entre 1 e 50")]
    public int Quantidade { get; set; }
}

public class PedidoFiltroQuery : PaginacaoQuery
{
    public CanalPedido? CanalPedido { get; set; }

    public StatusPedido? Status { get; set; }

    public Guid? UnidadeId { get; set; }
}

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

public class ItemPedidoResponse
{
    public Guid ProdutoId { get; set; }
    public string NomeProduto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Desconto { get; set; }
    public decimal Subtotal { get; set; }
}
