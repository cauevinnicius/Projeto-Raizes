using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.API.Extensions;
using RaizesDoNordeste.Application.DTOs;
using RaizesDoNordeste.Application.DTOs.Pagamentos;
using RaizesDoNordeste.Application.Services;

namespace RaizesDoNordeste.API.Controllers;

[ApiController]
[Route("api/pagamentos")]
[Authorize]
[Produces("application/json")]
public class PagamentosController : ControllerBase
{
    private readonly PagamentoService _pagamentos;
    private readonly ILogger<PagamentosController> _logger;

    public PagamentosController(PagamentoService pagamentos, ILogger<PagamentosController> logger)
    {
        _pagamentos = pagamentos;
        _logger = logger;
    }

    [EndpointSummary("Pagar pedido (gateway simulado)")]
    [EndpointDescription("Envia o pagamento para o gateway mock. Para cartão, informe tokenPagamento. " +
        "Tokens de teste: tok_recusado (recusa), tok_indisponivel (gateway fora do ar, 503), tok_lento (timeout, 503). " +
        "Qualquer outro token, ou PIX sem token, é aprovado. " +
        "Se o pedido já foi pago ou recusado, devolve o mesmo resultado com 200 e não cobra de novo.")]
    [HttpPost]
    [ProducesResponseType(typeof(PagamentoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(PagamentoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Pagar([FromBody] CriarPagamentoRequest request)
    {
        var resultado = await _pagamentos.ProcessarAsync(request, User.ParaUsuarioAtual());
        if (!resultado.Sucesso)
        {
            if (resultado.Falha == Application.Common.TipoFalha.ServicoIndisponivel)
                _logger.LogWarning("Gateway de pagamento indisponível para o pedido {PedidoId}", request.PedidoId);

            return this.RespostaDeFalha(resultado);
        }

        var (pagamento, jaProcessado) = resultado.Valor!;
        if (jaProcessado)
            return Ok(pagamento);

        _logger.LogInformation("Pagamento do pedido {PedidoId}: {Status}", pagamento.PedidoId, pagamento.StatusPagamento);
        return CreatedAtAction(nameof(ObterPorPedido), new { pedidoId = pagamento.PedidoId }, pagamento);
    }

    [EndpointSummary("Consultar pagamento de um pedido")]
    [HttpGet("pedido/{pedidoId:guid}")]
    [ProducesResponseType(typeof(PagamentoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorPedido(Guid pedidoId)
    {
        var resultado = await _pagamentos.ObterPorPedidoAsync(pedidoId, User.ParaUsuarioAtual());
        return resultado.Sucesso ? Ok(resultado.Valor) : this.RespostaDeFalha(resultado);
    }
}
