using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.API.Extensions;
using RaizesDoNordeste.Application.Common;
using RaizesDoNordeste.Application.DTOs;
using RaizesDoNordeste.Application.DTOs.Produtos;
using RaizesDoNordeste.Application.DTOs.Unidades;
using RaizesDoNordeste.Application.Security;
using RaizesDoNordeste.Application.Services;

namespace RaizesDoNordeste.API.Controllers;

[ApiController]
[Route("api/unidades")]
[Produces("application/json")]
public class UnidadesController : ControllerBase
{
    private readonly UnidadeService _unidades;
    private readonly ProdutoService _produtos;

    public UnidadesController(UnidadeService unidades, ProdutoService produtos)
    {
        _unidades = unidades;
        _produtos = produtos;
    }

    [EndpointSummary("Listar unidades")]
    [EndpointDescription("incluirInativas=true só funciona para Admin e Gerente.")]
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PaginaResponse<UnidadeResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Listar([FromQuery] PaginacaoQuery paginacao, [FromQuery] bool incluirInativas = false)
    {
        var podeVerInativas = incluirInativas && (User.IsInRole(Roles.Admin) || User.IsInRole(Roles.Gerente));
        return Ok(await _unidades.ListarAsync(paginacao, podeVerInativas));
    }

    [EndpointSummary("Buscar unidade por id")]
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(UnidadeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(Guid id)
    {
        var resultado = await _unidades.ObterAsync(id);
        return resultado.Sucesso ? Ok(resultado.Valor) : this.RespostaDeFalha(resultado);
    }

    [EndpointSummary("Cadastrar unidade (Admin)")]
    [EndpointDescription("formato: CozinhaCompleta ou Reduzido.")]
    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(UnidadeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar([FromBody] UnidadeRequest request)
    {
        var resultado = await _unidades.CriarAsync(request);
        if (!resultado.Sucesso)
            return this.RespostaDeFalha(resultado);

        return CreatedAtAction(nameof(Obter), new { id = resultado.Valor!.Id }, resultado.Valor);
    }

    [EndpointSummary("Atualizar unidade (Admin ou Gerente)")]
    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Gerente}")]
    [ProducesResponseType(typeof(UnidadeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] UnidadeRequest request)
    {
        var resultado = await _unidades.AtualizarAsync(id, request);
        return resultado.Sucesso ? Ok(resultado.Valor) : this.RespostaDeFalha(resultado);
    }

    [EndpointSummary("Cardápio da unidade")]
    [EndpointDescription("Mostra só os produtos ativos, com a quantidade em estoque e se está disponível.")]
    [HttpGet("{unidadeId:guid}/produtos")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PaginaResponse<ProdutoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cardapio(Guid unidadeId, [FromQuery] PaginacaoQuery paginacao)
    {
        var resultado = await _produtos.ListarCardapioAsync(unidadeId, paginacao);
        return resultado.Sucesso ? Ok(resultado.Valor) : this.RespostaDeFalha(resultado);
    }

    [EndpointSummary("Cadastrar produto na unidade (Admin ou Gerente)")]
    [EndpointDescription("Cria o produto já com o estoque inicial. Unidade de formato Reduzido aceita no máximo 15 produtos ativos.")]
    [HttpPost("{unidadeId:guid}/produtos")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Gerente}")]
    [ProducesResponseType(typeof(ProdutoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CriarProduto(Guid unidadeId, [FromBody] CriarProdutoRequest request)
    {
        var resultado = await _produtos.CriarAsync(unidadeId, request);
        if (!resultado.Sucesso)
            return this.RespostaDeFalha(resultado);

        return CreatedAtAction(nameof(ProdutosController.Obter), "Produtos", new { id = resultado.Valor!.Id }, resultado.Valor);
    }
}
