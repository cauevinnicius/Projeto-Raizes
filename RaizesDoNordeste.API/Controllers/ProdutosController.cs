using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.API.Extensions;
using RaizesDoNordeste.Application.DTOs;
using RaizesDoNordeste.Application.DTOs.Produtos;
using RaizesDoNordeste.Application.Security;
using RaizesDoNordeste.Application.Services;

namespace RaizesDoNordeste.API.Controllers;

/// <summary>
/// Produtos do cardápio
/// </summary>
[ApiController]
[Route("api/produtos")]
[Produces("application/json")]
public class ProdutosController : ControllerBase
{
    private readonly ProdutoService _produtos;

    public ProdutosController(ProdutoService produtos) => _produtos = produtos;

    /// <summary>
    /// Obter produto por ID
    /// </summary>
    /// <response code="200">Produto encontrado</response>
    /// <response code="404">Produto não encontrado</response>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ProdutoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(Guid id)
    {
        var resultado = await _produtos.ObterAsync(id);
        return resultado.Sucesso ? Ok(resultado.Valor) : this.RespostaDeFalha(resultado);
    }

    /// <summary>
    /// Atualizar produto (Admin ou Gerente)
    /// </summary>
    /// <remarks>
    /// Permite alterar nome, descrição, preço e disponibilidade (`ativo`).
    /// Desativar é a forma de tirar do cardápio itens sazonais fora de época, sem perder o histórico de pedidos.
    /// </remarks>
    /// <response code="200">Produto atualizado</response>
    /// <response code="400">Dados inválidos</response>
    /// <response code="401">Não autenticado</response>
    /// <response code="403">Perfil sem permissão</response>
    /// <response code="404">Produto não encontrado</response>
    /// <response code="409">Nome duplicado na unidade</response>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Gerente}")]
    [ProducesResponseType(typeof(ProdutoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarProdutoRequest request)
    {
        var resultado = await _produtos.AtualizarAsync(id, request);
        return resultado.Sucesso ? Ok(resultado.Valor) : this.RespostaDeFalha(resultado);
    }
}
