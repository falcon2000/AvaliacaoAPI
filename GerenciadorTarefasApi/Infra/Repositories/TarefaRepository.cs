using System;
using GerenciadorTarefasApi.Entities;
using GerenciadorTarefasApi.Infra.Context;
using GerenciadorTarefasApi.Infra.DTOs;
using GerenciadorTarefasApi.Infra.Repositories.Interfaces;

namespace GerenciadorTarefasApi.Infra.Repositories;

public class TarefaRepository : ITarefaRepository
{
    private readonly TarefaContext _context;

    public TarefaRepository(TarefaContext context)
    {
        _context = context;
    }

    public List<Tarefa> ObterTodos()
    {
        return _context.Tarefas.ToList();
    }

    public Tarefa Adicionar(Tarefa novaTarefa)
    {
        _context.Tarefas.Add(novaTarefa);
        _context.SaveChanges();
        return novaTarefa;
    }
}
