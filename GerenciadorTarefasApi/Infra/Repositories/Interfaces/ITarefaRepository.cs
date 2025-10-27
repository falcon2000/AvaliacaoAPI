using System;
using GerenciadorTarefasApi.Entities;

namespace GerenciadorTarefasApi.Infra.Repositories.Interfaces;

public interface ITarefaRepository
{
    List<Tarefa> ObterTodos();
    Tarefa? ObterPorId(int id);
    List<Tarefa> ObterUsuarioPorId(int usuarioId);
    Tarefa Adicionar(Tarefa novaTarefa);
    Tarefa? Atualizar(Tarefa tarefaAtualizada);
    bool Remover(int id);
    bool Existente(int id);
}
