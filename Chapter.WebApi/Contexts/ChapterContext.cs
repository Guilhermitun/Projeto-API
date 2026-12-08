using Chapter.WebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Chapter.WebApi.Contexts;

/// <summary>
/// Contexto de acesso ao banco Chapter (SQL Server).
/// </summary>
public class ChapterContext : DbContext
{
    public ChapterContext(DbContextOptions<ChapterContext> options) : base(options)
    {
    }

    public DbSet<Livro> Livros { get; set; } = null!;
    public DbSet<Usuario> Usuarios { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Livro>(entidade =>
        {
            entidade.ToTable("Livros");
            entidade.HasKey(livro => livro.Id);
            entidade.Property(livro => livro.Titulo).HasMaxLength(150).IsRequired();
            entidade.Property(livro => livro.QuantidadePaginas);
            entidade.Property(livro => livro.Disponivel).IsRequired();
        });

        modelBuilder.Entity<Usuario>(entidade =>
        {
            entidade.ToTable("Usuarios");
            entidade.HasKey(usuario => usuario.Id);
            entidade.Property(usuario => usuario.Email).HasMaxLength(255).IsRequired();
            entidade.HasIndex(usuario => usuario.Email).IsUnique();
            entidade.Property(usuario => usuario.Senha).HasMaxLength(120).IsRequired();
            entidade.Property(usuario => usuario.Tipo).IsRequired();
        });
    }
}
