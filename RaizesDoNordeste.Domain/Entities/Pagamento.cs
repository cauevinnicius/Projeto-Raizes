using RaizesDoNordeste.Domain.Enums;

namespace RaizesDoNordeste.Domain.Entities;

public class Pagamento : EntityBase
{
    public Guid PedidoId { get; set; }
    public FormaPagamento FormaPagamento { get; set; }
    public StatusPagamento StatusPagamento { get; set; } = StatusPagamento.Pendente;
    public decimal ValorProcessado { get; set; }

    // código que o gateway devolve (comprovante da transação)
    public string? CodigoTransacao { get; set; }

    // última mensagem recebida do gateway
    public string Resultado { get; set; } = string.Empty;

    public int Tentativas { get; set; }

    public Pedido? Pedido { get; set; }

    public Pagamento() { }

    public Pagamento(Guid pedidoId, decimal valorProcessado, FormaPagamento formaPagamento)
    {
        PedidoId = pedidoId;
        ValorProcessado = valorProcessado;
        FormaPagamento = formaPagamento;
    }

    public void RegistrarTentativa(StatusPagamento status, string resultado, string? codigoTransacao)
    {
        Tentativas++;
        StatusPagamento = status;
        Resultado = resultado;
        CodigoTransacao = codigoTransacao;
        DataAtualizacao = DateTime.UtcNow;
    }
}
