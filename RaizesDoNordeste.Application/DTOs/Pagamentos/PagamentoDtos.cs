using RaizesDoNordeste.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RaizesDoNordeste.Application.DTOs.Pagamentos;

public class CriarPagamentoRequest
{
    [Required(ErrorMessage = "pedidoId é obrigatório")]
    public Guid? PedidoId { get; set; }

    [Required(ErrorMessage = "formaPagamento é obrigatória (PIX, CREDITO ou DEBITO)")]
    [EnumDataType(typeof(FormaPagamento), ErrorMessage = "formaPagamento inválida (PIX, CREDITO ou DEBITO)")]
    public FormaPagamento? FormaPagamento { get; set; }

    // token do cartão gerado pelo front/gateway. A API nunca recebe o número do cartão.
    [StringLength(100)]
    public string? TokenPagamento { get; set; }
}

public class PagamentoResponse
{
    public Guid Id { get; set; }
    public Guid PedidoId { get; set; }
    public FormaPagamento FormaPagamento { get; set; }
    public StatusPagamento StatusPagamento { get; set; }
    public decimal ValorProcessado { get; set; }
    public string? CodigoTransacao { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public int Tentativas { get; set; }
    public StatusPedido StatusPedido { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime? DataAtualizacao { get; set; }
}

// JaProcessado = true quando o pedido já tinha pagamento finalizado (repetição da mesma chamada)
public record PagamentoProcessado(PagamentoResponse Pagamento, bool JaProcessado);
