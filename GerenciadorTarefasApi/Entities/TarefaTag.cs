using System;

namespace GerenciadorTarefasApi.Entities;

public class TarefaTag
{
    public int IdTarefa { get; set; }
    public int IdTag { get; set; }

    // Propriedades de navegação
    public Tarefa Tarefa { get; set; }
    public Tag Tag { get; set; }
}
