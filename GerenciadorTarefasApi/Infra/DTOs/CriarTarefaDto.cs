using System;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorTarefasApi.Infra.DTOs;

public class CriarTarefaDto
{
  [Required(ErrorMessage = "O nome da tarefa é obrigatório")]
  [StringLength(100, ErrorMessage = "O nome da tarefa não pode exceder 100 caracteres")]
  public string NomeTarefa { get; set; } = string.Empty;
  [Required(ErrorMessage = "A descrição é obrigatória")]
  [StringLength(100, ErrorMessage = "A descrição não pode exceder 150 caracteres")]
  public string Descricao { get; set; } = string.Empty;
  public DateTime DataCriacao { get; set; }
  public DateTime DataConclusao { get; set; }
  public bool Concluida { get; set; }
  public int UsuarioId { get; set;}
}  
