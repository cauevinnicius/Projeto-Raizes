namespace RaizesDoNordeste.Domain.Entities;

/// <summary>
/// Representa o programa de fidelização de um usuário
/// </summary>
public class Fidelidade : EntityBase
{
    public string UsuarioId { get; set; } = string.Empty;
    public int Pontos { get; set; }
    public bool ConsentimentoFidelizacao { get; set; } = false;
    public DateTime? DataConsentimento { get; set; }

    public Fidelidade() { }

    public Fidelidade(string usuarioId)
    {
        UsuarioId = usuarioId;
        Pontos = 0;
    }

    /// <summary>
    /// Acumula pontos na fidelização (1 ponto = R$ 1)
    /// </summary>
    public void AcumularPontos(decimal valor)
    {
        if (ConsentimentoFidelizacao)
        {
            Pontos += (int)Math.Floor(valor);
            DataAtualizacao = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Resgata pontos (deduz do saldo)
    /// </summary>
    public bool ResgatarPontos(int pontos)
    {
        if (Pontos >= pontos)
        {
            Pontos -= pontos;
            DataAtualizacao = DateTime.UtcNow;
            return true;
        }
        return false;
    }
}
