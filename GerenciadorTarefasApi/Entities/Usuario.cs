using System;

namespace GerenciadorTarefasApi.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }

    // Propriedade de navegação para Tarefas
    public ICollection<Tarefa> Tarefas { get; set; }
}
