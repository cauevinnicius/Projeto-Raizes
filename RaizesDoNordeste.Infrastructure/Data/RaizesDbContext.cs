using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RaizesDoNordeste.Domain.Entities;

namespace RaizesDoNordeste.Infrastructure.Data;

/// <summary>
/// DbContext principal da aplicação Raízes do Nordeste
/// </summary>
public class RaizesDbContext : IdentityDbContext
{
    public RaizesDbContext(DbContextOptions<RaizesDbContext> options) : base(options)
    {
    }

    public DbSet<Unidade> Unidades { get; set; } = null!;
    public DbSet<Produto> Produtos { get; set; } = null!;
    public DbSet<Estoque> Estoques { get; set; } = null!;
    public DbSet<Pedido> Pedidos { get; set; } = null!;
    public DbSet<ItemPedido> ItensPedido { get; set; } = null!;
    public DbSet<Pagamento> Pagamentos { get; set; } = null!;
    public DbSet<Fidelidade> Fidelidades { get; set; } = null!;
    public DbSet<AuditoriaLog> AuditoriaLogs { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurações de Unidade
        modelBuilder.Entity<Unidade>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Endereco).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Telefone).HasMaxLength(20);
            entity.Property(e => e.Uf).IsRequired().HasMaxLength(2);
            entity.Property(e => e.Formato).IsRequired().HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.Ativa).IsRequired();
            entity.Property(e => e.DataCriacao).IsRequired();
            entity.HasQueryFilter(e => !e.Deletado);
            entity.HasIndex(e => e.Nome).IsUnique();
            entity.HasIndex(e => e.Uf);
        });

        // Configurações de Produto
        modelBuilder.Entity<Produto>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Descricao).HasMaxLength(1000);
            entity.Property(e => e.Preco).HasPrecision(10, 2).IsRequired();
            entity.Property(e => e.Ativo).IsRequired();
            entity.HasQueryFilter(e => !e.Deletado);
            entity.HasIndex(e => new { e.UnidadeId, e.Nome }).IsUnique();
            entity.HasOne(e => e.Unidade)
                .WithMany(u => u.Produtos)
                .HasForeignKey(e => e.UnidadeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configurações de Estoque
        modelBuilder.Entity<Estoque>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Quantidade).IsRequired();
            entity.Property(e => e.QuantidadeMinima).IsRequired();
            entity.HasQueryFilter(e => !e.Deletado);
            entity.HasOne(e => e.Unidade)
                .WithMany(u => u.Estoques)
                .HasForeignKey(e => e.UnidadeId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Produto)
                .WithMany(p => p.Estoques)
                .HasForeignKey(e => e.ProdutoId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(new[] { nameof(Estoque.UnidadeId), nameof(Estoque.ProdutoId) }).IsUnique();
        });

        // Configurações de Pedido
        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UsuarioId).IsRequired().HasMaxLength(450);
            // Enums gravados como texto: legíveis no banco e estáveis se a ordem do enum mudar
            entity.Property(e => e.CanalPedido).IsRequired().HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.StatusPedido).IsRequired().HasConversion<string>().HasMaxLength(30);
            entity.HasOne<IdentityUser>()
                .WithMany()
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.Property(e => e.ValorTotal).HasPrecision(10, 2).IsRequired();
            entity.Property(e => e.Observacoes).HasMaxLength(500);
            entity.HasQueryFilter(e => !e.Deletado);
            entity.HasOne(e => e.Unidade)
                .WithMany(u => u.Pedidos)
                .HasForeignKey(e => e.UnidadeId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(e => e.Itens)
                .WithOne(i => i.Pedido)
                .HasForeignKey(i => i.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(new[] { nameof(Pedido.UsuarioId), nameof(Pedido.DataCriacao) });
            entity.HasIndex(new[] { nameof(Pedido.UnidadeId), nameof(Pedido.StatusPedido) });
            entity.HasIndex(e => e.CanalPedido);
        });

        // Configurações de ItemPedido
        modelBuilder.Entity<ItemPedido>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Quantidade).IsRequired();
            entity.Property(e => e.PrecoUnitario).HasPrecision(10, 2).IsRequired();
            entity.Property(e => e.Desconto).HasPrecision(10, 2).IsRequired().HasDefaultValue(0);
            entity.HasQueryFilter(e => !e.Deletado);
            entity.HasOne(e => e.Produto)
                .WithMany(p => p.ItensPedido)
                .HasForeignKey(e => e.ProdutoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configurações de Pagamento
        modelBuilder.Entity<Pagamento>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.StatusPagamento).IsRequired().HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.Resultado).HasMaxLength(1000);
            entity.Property(e => e.ValorProcessado).HasPrecision(10, 2).IsRequired();
            entity.HasQueryFilter(e => !e.Deletado);
            entity.HasOne(e => e.Pedido)
                .WithOne(p => p.Pagamento)
                .HasForeignKey<Pagamento>(e => e.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configurações de Fidelidade
        modelBuilder.Entity<Fidelidade>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Pontos).IsRequired().HasDefaultValue(0);
            entity.Property(e => e.ConsentimentoFidelizacao).IsRequired().HasDefaultValue(false);
            entity.HasQueryFilter(e => !e.Deletado);
            entity.Property(e => e.UsuarioId).IsRequired().HasMaxLength(450);
            entity.HasIndex(e => e.UsuarioId).IsUnique();
            entity.HasOne<IdentityUser>()
                .WithOne()
                .HasForeignKey<Fidelidade>(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configurações de AuditoriaLog
        modelBuilder.Entity<AuditoriaLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Acao).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Descricao).HasMaxLength(2000);
            entity.Property(e => e.IpAddress).HasMaxLength(50);
            // Sem FK: o log de auditoria deve sobreviver à exclusão/anonimização do usuário
            entity.Property(e => e.UsuarioId).HasMaxLength(450);
            entity.HasQueryFilter(e => !e.Deletado);
            entity.HasIndex(e => e.DataCriacao);
            entity.HasIndex(e => e.UsuarioId);
        });
    }
}
