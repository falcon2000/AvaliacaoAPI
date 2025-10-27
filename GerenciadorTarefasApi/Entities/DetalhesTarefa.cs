using System;

namespace GerenciadorTarefasApi.Entities;

public class DetalhesTarefa
{
    public int IdTarefa { get; set; }
    public int Prioridade { get; set; }
    public string NotasAdicionais { get; set; }

    // Propriedade de navegação
    public Tarefa Tarefa { get; set; }
}

