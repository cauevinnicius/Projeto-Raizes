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

/// <summary>
/// Unidades da rede e cardápio por unidade
/// </summary>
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

    /// <summary>
    /// Listar unidades (paginado)
    /// </summary>
    /// <remarks>
    /// Público. Por padrão lista apenas unidades ativas; `incluirInativas=true` só tem efeito
    /// para os perfis Admin e Gerente.
    /// </remarks>
    /// <response code="200">Página de unidades</response>
    /// <response code="400">Parâmetros de paginação inválidos</response>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PaginaResponse<UnidadeResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Listar([FromQuery] PaginacaoQuery paginacao, [FromQuery] bool incluirInativas = false)
    {
        var podeVerInativas = incluirInativas && (User.IsInRole(Roles.Admin) || User.IsInRole(Roles.Gerente));
        return Ok(await _unidades.ListarAsync(paginacao, podeVerInativas));
    }

    /// <summary>
    /// Obter unidade por ID
    /// </summary>
    /// <response code="200">Unidade encontrada</response>
    /// <response code="404">Unidade não encontrada</response>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(UnidadeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(Guid id)
    {
        var resultado = await _unidades.ObterAsync(id);
        return resultado.Sucesso ? Ok(resultado.Valor) : this.RespostaDeFalha(resultado);
    }

    /// <summary>
    /// Cadastrar unidade (somente Admin)
    /// </summary>
    /// <response code="201">Unidade criada</response>
    /// <response code="400">Dados inválidos</response>
    /// <response code="401">Não autenticado</response>
    /// <response code="403">Perfil sem permissão (apenas Admin)</response>
    /// <response code="409">Nome de unidade já utilizado</response>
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

    /// <summary>
    /// Atualizar unidade (Admin ou Gerente)
    /// </summary>
    /// <response code="200">Unidade atualizada</response>
    /// <response code="400">Dados inválidos</response>
    /// <response code="401">Não autenticado</response>
    /// <response code="403">Perfil sem permissão</response>
    /// <response code="404">Unidade não encontrada</response>
    /// <response code="409">Nome de unidade já utilizado</response>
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

    /// <summary>
    /// Cardápio da unidade (paginado)
    /// </summary>
    /// <remarks>
    /// Público. Retorna apenas produtos ativos, com a quantidade em estoque da unidade e o indicador
    /// `disponivel` (ativo e com estoque &gt; 0).
    /// </remarks>
    /// <response code="200">Página do cardápio</response>
    /// <response code="400">Parâmetros de paginação inválidos</response>
    /// <response code="404">Unidade não encontrada ou inativa</response>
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

    /// <summary>
    /// Cadastrar produto no cardápio da unidade (Admin ou Gerente)
    /// </summary>
    /// <remarks>
    /// Cria o produto e o registro de estoque inicial na unidade.
    /// Unidades de formato **Reduzido** aceitam no máximo 15 produtos ativos.
    /// </remarks>
    /// <response code="201">Produto criado</response>
    /// <response code="400">Dados inválidos</response>
    /// <response code="401">Não autenticado</response>
    /// <response code="403">Perfil sem permissão</response>
    /// <response code="404">Unidade não encontrada</response>
    /// <response code="409">Nome duplicado na unidade ou limite do formato reduzido atingido</response>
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
