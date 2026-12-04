using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.API.Extensions;
using RaizesDoNordeste.Application.Common;
using RaizesDoNordeste.Application.DTOs;
using RaizesDoNordeste.Application.DTOs.Pedidos;
using RaizesDoNordeste.Application.Services;

namespace RaizesDoNordeste.API.Controllers;

/// <summary>
/// Pedidos multicanal (APP, TOTEM, BALCAO, PICKUP, WEB)
/// </summary>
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

    /// <summary>
    /// Criar pedido
    /// </summary>
    /// <remarks>
    /// Qualquer usuário autenticado. `canalPedido` é obrigatório.
    /// O valor de cada item vem do cardápio da unidade (o cliente não envia preço).
    /// O estoque é reservado na criação; o pedido nasce com status `AguardandoPagamento`.
    ///
    /// Exemplo:
    ///
    ///     {
    ///       "unidadeId": "id-da-unidade",
    ///       "canalPedido": "APP",
    ///       "observacoes": "Sem cebola",
    ///       "itens": [ { "produtoId": "id-do-produto", "quantidade": 2 } ]
    ///     }
    /// </remarks>
    /// <response code="201">Pedido criado</response>
    /// <response code="400">Dados inválidos (ex.: canalPedido ausente ou inválido, sem itens)</response>
    /// <response code="401">Não autenticado</response>
    /// <response code="404">Unidade ou produto inexistente</response>
    /// <response code="409">Estoque insuficiente, produto indisponível ou unidade inativa</response>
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

    /// <summary>
    /// Listar pedidos (paginado, com filtros)
    /// </summary>
    /// <remarks>
    /// Filtros opcionais: `canalPedido`, `status`, `unidadeId`.
    /// Clientes veem apenas os próprios pedidos; Admin, Gerente e Atendente veem todos.
    ///
    /// Exemplo: `GET /api/pedidos?canalPedido=APP&amp;status=AguardandoPagamento&amp;page=1&amp;limit=10`
    /// </remarks>
    /// <response code="200">Página de pedidos</response>
    /// <response code="400">Filtro ou paginação inválidos</response>
    /// <response code="401">Não autenticado</response>
    [HttpGet]
    [ProducesResponseType(typeof(PaginaResponse<PedidoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Listar([FromQuery] PedidoFiltroQuery filtro)
        => Ok(await _pedidos.ListarAsync(filtro, User.ParaUsuarioAtual()));

    /// <summary>
    /// Obter pedido por ID
    /// </summary>
    /// <response code="200">Pedido encontrado</response>
    /// <response code="401">Não autenticado</response>
    /// <response code="404">Pedido inexistente ou de outro cliente</response>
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
