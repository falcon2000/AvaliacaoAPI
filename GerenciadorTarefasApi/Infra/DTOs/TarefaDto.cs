using System;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorTarefasApi.Infra.DTOs;

public class TarefaDto
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Descricao { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime? DataConclusao { get; set; }
    public bool Concluida { get; set; }
    public int IdUsuario { get; set; }
    public string NomeUsuario { get; set; }
    public List<string> Tags { get; set; }
    public DetalhesTarefaDto Detalhes { get; set; }
}

public class CriarTarefaDto
{
    [Required(ErrorMessage = "O título da tarefa é obrigatório")]
    [StringLength(100, ErrorMessage = "O título deve ter no máximo 100 caracteres")]
    public string Titulo { get; set; }

    [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres")]
    public string Descricao { get; set; }

    [Required(ErrorMessage = "O ID do usuário é obrigatório")]
    public int IdUsuario { get; set; }

    public List<int> IdTag { get; set; }

    public CriarDetalhesTarefaDto Detalhes { get; set; }
}

public class AtualizarTarefaDto
{
    [Required(ErrorMessage = "O título da tarefa é obrigatório")]
    [StringLength(100, ErrorMessage = "O título deve ter no máximo 100 caracteres")]
    public string Titulo { get; set; }

    [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres")]
    public string Descricao { get; set; }

    public bool Concluida { get; set; }

    public List<int> IdTag { get; set; }
}

