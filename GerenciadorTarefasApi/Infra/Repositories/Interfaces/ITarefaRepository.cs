using System;
using GerenciadorTarefasApi.Entities;
using GerenciadorTarefasApi.Infra.DTOs;

namespace GerenciadorTarefasApi.Infra.Repositories.Interfaces;

public interface ITarefaRepository
{
  List<Tarefa> ObterTodos();
  CriarTarefaDto Adicionar(CriarTarefaDto novaTarefa);
}
