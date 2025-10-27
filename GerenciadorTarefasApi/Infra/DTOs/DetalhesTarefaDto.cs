using System;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorTarefasApi.Infra.DTOs;

public class DetalhesTarefaDto
{
    public int IdTarefa { get; set; }
    public int Prioridade { get; set; }
    public string NotasAdicionais { get; set; }
}

public class CriarDetalhesTarefaDto
{
    [Range(0, 2, ErrorMessage = "A prioridade deve estar entre 0 (Baixa), 1 (Média) e 2 (Alta)")]
    public int Prioridade { get; set; } = 0;

    public string NotasAdicionais { get; set; }
}
