using System;
using GerenciadorTarefasApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorTarefasApi.Infra.Context;

public class TarefaContext : DbContext
{
  public TarefaContext(DbContextOptions<TarefaContext> options) : base(options) { }

  public DbSet<Tarefa> Tarefas { get; set; }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Tarefa>(entity =>
    {
      entity.ToTable("TB_TAREFA");
      entity.HasKey(c => c.Id);
      entity.Property(c => c.Id).HasColumnName("id_tarefa");
      entity.Property(c => c.NomeTarefa).HasColumnName("NomeTarefa").IsRequired().HasMaxLength(100);
      entity.Property(c => c.Descricao).HasColumnName("Descricao").IsRequired().HasMaxLength(150);;
      entity.Property(c => c.DataCriacao).HasColumnName("data_criacao");
      entity.Property(c => c.DataConclusao).HasColumnName("data_conclusao");
      entity.Property(c => c.Concluida).HasColumnName("concluida");
      entity.Property(c => c.UsuarioId).HasColumnName("id_usuario");
    });
  }
}