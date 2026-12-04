using Moq;
using RaizesDoNordeste.Application.Common;
using RaizesDoNordeste.Application.DTOs.Unidades;
using RaizesDoNordeste.Application.Services;
using RaizesDoNordeste.Domain.Entities;
using RaizesDoNordeste.Domain.Enums;
using RaizesDoNordeste.Domain.Interfaces;
using Xunit;

namespace RaizesDoNordeste.Tests.Services;

public class UnidadeServiceTests
{
    private readonly Mock<IUnidadeRepository> _repo = new();
    private readonly UnidadeService _service;

    public UnidadeServiceTests() => _service = new UnidadeService(_repo.Object);

    private static UnidadeRequest RequestValido() => new()
    {
        Nome = "Natal Ponta Negra",
        Endereco = "Av. Roberto Freire, 1000",
        Uf = "rn",
        Formato = FormatoUnidade.CozinhaCompleta
    };

    [Fact]
    public async Task Criar_ComDadosValidos_DeveSalvarComUfMaiuscula()
    {
        _repo.Setup(r => r.NomeEmUsoAsync(It.IsAny<string>(), null)).ReturnsAsync(false);

        var resultado = await _service.CriarAsync(RequestValido());

        Assert.True(resultado.Sucesso);
        Assert.Equal("RN", resultado.Valor!.Uf);
        _repo.Verify(r => r.AdicionarAsync(It.IsAny<Unidade>()), Times.Once);
        _repo.Verify(r => r.SalvarAlteracoesAsync(), Times.Once);
    }

    [Fact]
    public async Task Criar_ComNomeDuplicado_DeveRetornarConflito()
    {
        _repo.Setup(r => r.NomeEmUsoAsync(It.IsAny<string>(), null)).ReturnsAsync(true);

        var resultado = await _service.CriarAsync(RequestValido());

        Assert.Equal(TipoFalha.Conflito, resultado.Falha);
        _repo.Verify(r => r.AdicionarAsync(It.IsAny<Unidade>()), Times.Never);
    }

    [Fact]
    public async Task Atualizar_UnidadeInexistente_DeveRetornarNaoEncontrado()
    {
        _repo.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync((Unidade?)null);

        var resultado = await _service.AtualizarAsync(Guid.NewGuid(), RequestValido());

        Assert.Equal(TipoFalha.NaoEncontrado, resultado.Falha);
    }
}
