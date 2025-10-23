using System;

namespace GerenciadorTarefasApi.Infra.DTOs;

public class TarefaDto
{
  public int Id { get; set; }
  public string NomeTarefa { get; set; } = string.Empty;
  public string Descricao { get; set; } = string.Empty;
  public DateTime DataCriacao { get; set; }
  public DateTime DataConclusao { get; set; }
  public bool Concluida { get; set; }
  public int UsuarioId { get; set;}
}  
