using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.API.Extensions;
using RaizesDoNordeste.Application.Common;
using RaizesDoNordeste.Application.DTOs;
using RaizesDoNordeste.Application.DTOs.Pedidos;
using RaizesDoNordeste.Application.Services;

namespace RaizesDoNordeste.API.Controllers;

[ApiController]
[Route("api/pedidos")]
[Authorize]
[Produces("application/json")]
public class PedidosController : ControllerBase
{
    private readonly PedidoService _pedidos;
    private readonly ILogger<PedidosController> _logger;

    public PedidosController(PedidoService pedidos, ILogger<PedidosController> logger)
    {
        _pedidos = pedidos;
        _logger = logger;
    }

    [EndpointSummary("Criar pedido")]
    [EndpointDescription("canalPedido é obrigatório (APP, TOTEM, BALCAO, PICKUP ou WEB). O preço vem do cardápio e o estoque é reservado na hora. O pedido começa como AguardandoPagamento.")]
    [HttpPost]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar([FromBody] CriarPedidoRequest request)
    {
        var resultado = await _pedidos.CriarAsync(request, User.ParaUsuarioAtual());
        if (!resultado.Sucesso)
            return this.RespostaDeFalha(resultado);

        _logger.LogInformation("Pedido {PedidoId} criado. Canal: {Canal}. Valor: {Valor}",
            resultado.Valor!.Id, resultado.Valor.CanalPedido, resultado.Valor.ValorTotal);

        return CreatedAtAction(nameof(Obter), new { id = resultado.Valor.Id }, resultado.Valor);
    }

    [EndpointSummary("Listar pedidos")]
    [EndpointDescription("Filtros opcionais: canalPedido, status e unidadeId. Cliente vê só os próprios pedidos.")]
    [HttpGet]
    [ProducesResponseType(typeof(PaginaResponse<PedidoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Listar([FromQuery] PedidoFiltroQuery filtro)
        => Ok(await _pedidos.ListarAsync(filtro, User.ParaUsuarioAtual()));

    [EndpointSummary("Buscar pedido por id")]
    [EndpointDescription("Cliente só consegue ver os próprios pedidos.")]
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(Guid id)
    {
        var resultado = await _pedidos.ObterAsync(id, User.ParaUsuarioAtual());
        return resultado.Sucesso ? Ok(resultado.Valor) : this.RespostaDeFalha(resultado);
    }
}
