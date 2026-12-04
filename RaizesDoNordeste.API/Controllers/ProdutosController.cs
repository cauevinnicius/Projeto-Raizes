using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.API.Extensions;
using RaizesDoNordeste.Application.DTOs;
using RaizesDoNordeste.Application.DTOs.Produtos;
using RaizesDoNordeste.Application.Security;
using RaizesDoNordeste.Application.Services;

namespace RaizesDoNordeste.API.Controllers;

[ApiController]
[Route("api/produtos")]
[Produces("application/json")]
public class ProdutosController : ControllerBase
{
    private readonly ProdutoService _produtos;

    public ProdutosController(ProdutoService produtos) => _produtos = produtos;

    [EndpointSummary("Buscar produto por id")]
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ProdutoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PadraoErroResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(Guid id)
    {
        var resultado = await _produtos.ObterAsync(id);
        return resultado.Sucesso ? Ok(resultado.Valor) : this.RespostaDeFalha(resultado);
    }

    [EndpointSummary("Atualizar produto (Admin ou Gerente)")]
    [EndpointDescription("Use ativo=false para tirar o produto do cardápio (ex: produto sazonal fora de época).")]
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
