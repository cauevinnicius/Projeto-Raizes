using Moq;
using RaizesDoNordeste.Application.Common;
using RaizesDoNordeste.Application.DTOs.Produtos;
using RaizesDoNordeste.Application.Services;
using RaizesDoNordeste.Domain.Entities;
using RaizesDoNordeste.Domain.Enums;
using RaizesDoNordeste.Domain.Interfaces;
using Xunit;

namespace RaizesDoNordeste.Tests.Services;

public class ProdutoServiceTests
{
    private readonly Mock<IProdutoRepository> _produtos = new();
    private readonly Mock<IUnidadeRepository> _unidades = new();
    private readonly ProdutoService _service;

    public ProdutoServiceTests() => _service = new ProdutoService(_produtos.Object, _unidades.Object);

    private static CriarProdutoRequest RequestValido() => new()
    {
        Nome = "Baião de Dois",
        Preco = 29.90m,
        EstoqueInicial = 20
    };

    [Fact]
    public async Task Criar_ComUnidadeValida_DeveCriarProdutoComEstoqueInicial()
    {
        var unidade = new Unidade("Fortaleza", "Rua A", "", "CE");
        _unidades.Setup(u => u.ObterPorIdAsync(unidade.Id)).ReturnsAsync(unidade);

        var resultado = await _service.CriarAsync(unidade.Id, RequestValido());

        Assert.True(resultado.Sucesso);
        Assert.Equal(20, resultado.Valor!.QuantidadeEmEstoque);
        Assert.True(resultado.Valor.Disponivel);
        _produtos.Verify(p => p.AdicionarAsync(It.IsAny<Produto>(), It.Is<Estoque>(e => e.Quantidade == 20)), Times.Once);
    }

    [Fact]
    public async Task Criar_EmUnidadeInexistente_DeveRetornarNaoEncontrado()
    {
        _unidades.Setup(u => u.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync((Unidade?)null);

        var resultado = await _service.CriarAsync(Guid.NewGuid(), RequestValido());

        Assert.Equal(TipoFalha.NaoEncontrado, resultado.Falha);
    }

    [Fact]
    public async Task Criar_EmUnidadeReduzidaNoLimite_DeveRetornarConflito()
    {
        var unidade = new Unidade("Quiosque", "Shopping", "", "BA", FormatoUnidade.Reduzido);
        _unidades.Setup(u => u.ObterPorIdAsync(unidade.Id)).ReturnsAsync(unidade);
        _produtos.Setup(p => p.ListarPorUnidadeAsync(unidade.Id, 1, 1, true))
            .ReturnsAsync((new List<Produto>(), ProdutoService.LimiteCardapioFormatoReduzido));

        var resultado = await _service.CriarAsync(unidade.Id, RequestValido());

        Assert.Equal(TipoFalha.Conflito, resultado.Falha);
        _produtos.Verify(p => p.AdicionarAsync(It.IsAny<Produto>(), It.IsAny<Estoque>()), Times.Never);
    }

    [Fact]
    public async Task Cardapio_DeUnidadeInativa_DeveRetornarNaoEncontrado()
    {
        var unidade = new Unidade("Fechada", "Rua B", "", "PE") { Ativa = false };
        _unidades.Setup(u => u.ObterPorIdAsync(unidade.Id)).ReturnsAsync(unidade);

        var resultado = await _service.ListarCardapioAsync(unidade.Id, new PaginacaoQuery());

        Assert.Equal(TipoFalha.NaoEncontrado, resultado.Falha);
    }

    [Fact]
    public async Task Cardapio_ProdutoSemEstoque_DeveAparecerIndisponivel()
    {
        var unidade = new Unidade("Recife", "Rua C", "", "PE");
        var produto = new Produto(unidade.Id, "Tapioca", "", 10m);
        produto.Estoques.Add(new Estoque(unidade.Id, produto.Id, 0));
        _unidades.Setup(u => u.ObterPorIdAsync(unidade.Id)).ReturnsAsync(unidade);
        _produtos.Setup(p => p.ListarPorUnidadeAsync(unidade.Id, 1, 10, true))
            .ReturnsAsync((new List<Produto> { produto }, 1));

        var resultado = await _service.ListarCardapioAsync(unidade.Id, new PaginacaoQuery());

        Assert.True(resultado.Sucesso);
        Assert.False(resultado.Valor!.Dados.Single().Disponivel);
    }
}
