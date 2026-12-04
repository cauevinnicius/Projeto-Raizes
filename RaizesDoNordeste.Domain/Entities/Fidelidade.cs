namespace RaizesDoNordeste.Domain.Entities;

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

    public void AcumularPontos(decimal valor)
    {
        if (ConsentimentoFidelizacao)
        {
            Pontos += (int)Math.Floor(valor);
            DataAtualizacao = DateTime.UtcNow;
        }
    }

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
