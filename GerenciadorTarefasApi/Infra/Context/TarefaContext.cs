using System;
using GerenciadorTarefasApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorTarefasApi.Infra.Context;

public class TarefaContext : DbContext
{
    public TarefaContext(DbContextOptions<TarefaContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Tarefa> Tarefas { get; set; }
    public DbSet<DetalhesTarefa> DetalhesTarefas { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<TarefaTag> TarefaTags { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //Usuario
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("TB_USUARIOS");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id_usuario").UseIdentityColumn();
            entity.Property(e => e.Nome).HasColumnName("nome_usuario").IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).HasColumnName("email_usuario").IsRequired().HasMaxLength(150);
            entity.HasIndex(e => e.Email).IsUnique();
        });

        //Tarefa
        modelBuilder.Entity<Tarefa>(entity =>
        {
            entity.ToTable("TB_TAREFAS");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id_tarefa").UseIdentityColumn();
            entity.Property(e => e.Titulo).HasColumnName("titulo_tarefa").IsRequired().HasMaxLength(100);
            entity.Property(e => e.Descricao).HasColumnName("descricao_tarefa").HasMaxLength(500);
            entity.Property(e => e.DataCriacao).HasColumnName("data_criacao").IsRequired();
            entity.Property(e => e.DataConclusao).HasColumnName("data_conclusao");
            entity.Property(e => e.Concluida).HasColumnName("concluida").IsRequired();
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario").IsRequired();

            // Relacionamento com Usuario (N:1)
            entity.HasOne(e => e.Usuario)
                .WithMany(u => u.Tarefas)
                .HasForeignKey(e => e.IdUsuario)
                .HasConstraintName("fk_usuario_tarefa");
        });

        //DetalhesTarefa    
        modelBuilder.Entity<DetalhesTarefa>(entity =>
        {
            entity.ToTable("TB_DETALHES_TAREFA");
            entity.HasKey(e => e.IdTarefa);
            entity.Property(e => e.IdTarefa).HasColumnName("id_tarefa");
            entity.Property(e => e.Prioridade).HasColumnName("prioridade").IsRequired();
            entity.Property(e => e.NotasAdicionais).HasColumnName("notas_adicionais");

            // Relacionamento com Tarefa (1:1)
            entity.HasOne(e => e.Tarefa)
                .WithOne(t => t.DetalhesTarefa)
                .HasForeignKey<DetalhesTarefa>(e => e.IdTarefa)
                .HasConstraintName("fk_tarefa_detalhes")
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Tag
        modelBuilder.Entity<Tag>(entity =>
        {
            entity.ToTable("TB_TAGS");
            entity.HasKey(e => e.IdTag);
            entity.Property(e => e.IdTag).HasColumnName("id_tag").UseIdentityColumn();
            entity.Property(e => e.NomeTag).HasColumnName("nome_tag").IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.NomeTag).IsUnique();
        });

        // TarefaTag
        modelBuilder.Entity<TarefaTag>(entity =>
        {
            entity.ToTable("TB_TAREFAS_TAGS");
            entity.HasKey(e => new { e.IdTarefa, e.IdTag });
            entity.Property(e => e.IdTarefa).HasColumnName("id_tarefa");
            entity.Property(e => e.IdTag).HasColumnName("id_tag");

            // Relacionamento com Tarefa
            entity.HasOne(e => e.Tarefa)
                .WithMany(t => t.TarefaTags)
                .HasForeignKey(e => e.IdTarefa)
                .HasConstraintName("fk_tarefatag_tarefa")
                .OnDelete(DeleteBehavior.Cascade);

            // Relacionamento com Tag
            entity.HasOne(e => e.Tag)
                .WithMany(t => t.TarefaTags)
                .HasForeignKey(e => e.IdTag)
                .HasConstraintName("fk_tarefatag_tag")
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
