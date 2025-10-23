using System;
using GerenciadorTarefasApi.Entities;
using GerenciadorTarefasApi.Infra.DTOs;

namespace GerenciadorTarefasApi.Services.Interfaces;

public interface ITarefaService
{
  List<Tarefa> ObterTodos();
  CriarTarefaDto Adicionar(CriarTarefaDto novaTarefa);
}
