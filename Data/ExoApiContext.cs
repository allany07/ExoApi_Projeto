using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Data;

public class ExoApiContext(DbContextOptions<ExoApiContext> options) : DbContext(options)
{
    public DbSet<Projeto> Projetos => Set<Projeto>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Projeto>(entity =>
        {
            entity.ToTable("Projetos");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nome).HasMaxLength(150).IsRequired();
            entity.Property(p => p.Descricao).HasMaxLength(1000);
            entity.Property(p => p.Status).HasMaxLength(40).IsRequired();
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            // Mantém o nome da tabela Usuarios do SQL enviado pelo estudante.
            entity.ToTable("Usuarios");
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Email).HasMaxLength(255).IsRequired();
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Senha).HasMaxLength(100).IsRequired();
            entity.Property(u => u.Perfil).HasMaxLength(30).IsRequired();
        });
    }
}
