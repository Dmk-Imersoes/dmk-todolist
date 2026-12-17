using Microsoft.EntityFrameworkCore;
using TodoList.Api.Models;

namespace TodoList.Api.Data;

/// <summary>Mapeia as tabelas definidas em specs/data-modeling.md.</summary>
public class TodoListContext(DbContextOptions<TodoListContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Tarefa> Tarefas => Set<Tarefa>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // O provedor MySQL ignora UseCollation. As collations são definidas por SQL na migration CriacaoInicial.

        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("usuarios");

            e.Property(u => u.Id).HasColumnName("id");
            e.Property(u => u.Nome).HasColumnName("usuario").HasMaxLength(30);
            e.Property(u => u.SenhaHash).HasColumnName("senha_hash").HasMaxLength(255);

            e.HasIndex(u => u.Nome).IsUnique().HasDatabaseName("uk_usuarios_usuario");
        });

        modelBuilder.Entity<Tarefa>(e =>
        {
            e.ToTable("tarefas", t =>
            {
                t.HasCheckConstraint("ck_tarefas_titulo", "CHAR_LENGTH(TRIM(titulo)) > 0");
                t.HasCheckConstraint("ck_tarefas_situacao", "situacao IN ('PENDENTE', 'EM_ANDAMENTO', 'CONCLUIDA')");
            });

            e.Property(t => t.Id).HasColumnName("id");
            e.Property(t => t.UsuarioId).HasColumnName("usuario_id");
            e.Property(t => t.Titulo).HasColumnName("titulo").HasMaxLength(100);
            e.Property(t => t.Descricao).HasColumnName("descricao").HasMaxLength(1000);
            e.Property(t => t.Situacao).HasColumnName("situacao").HasMaxLength(20)
                .HasConversion(s => ParaBanco(s), s => DoBanco(s))
                .HasDefaultValue(Situacao.Pendente);
            e.Property(t => t.CriadaEm).HasColumnName("criada_em").HasColumnType("datetime(6)")
                .HasConversion(d => d, d => DateTime.SpecifyKind(d, DateTimeKind.Utc));

            e.HasOne<Usuario>().WithMany().HasForeignKey(t => t.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_tarefas_usuarios");
            e.HasIndex(t => new { t.UsuarioId, t.CriadaEm }).HasDatabaseName("ix_tarefas_usuario_criada_em");
        });
    }

    private static string ParaBanco(Situacao situacao) => situacao switch
    {
        Situacao.Pendente => "PENDENTE",
        Situacao.EmAndamento => "EM_ANDAMENTO",
        Situacao.Concluida => "CONCLUIDA",
        _ => throw new ArgumentOutOfRangeException(nameof(situacao))
    };

    private static Situacao DoBanco(string valor) => valor switch
    {
        "PENDENTE" => Situacao.Pendente,
        "EM_ANDAMENTO" => Situacao.EmAndamento,
        "CONCLUIDA" => Situacao.Concluida,
        _ => throw new ArgumentOutOfRangeException(nameof(valor))
    };
}
