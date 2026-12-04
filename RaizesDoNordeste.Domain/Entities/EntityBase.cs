namespace RaizesDoNordeste.Domain.Entities;

public abstract class EntityBase
{
    public Guid Id { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime? DataAtualizacao { get; set; }
    public bool Deletado { get; set; }

    protected EntityBase()
    {
        Id = Guid.NewGuid();
        DataCriacao = DateTime.UtcNow;
        Deletado = false;
    }
}
