using System;
using GerenciadorTarefasApi.Entities;
using GerenciadorTarefasApi.Infra.Context;
using GerenciadorTarefasApi.Infra.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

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
        return _context.Tarefas
            .Include(t => t.Usuario)
            .Include(t => t.DetalhesTarefa)
            .Include(t => t.TarefaTags)
                .ThenInclude(tt => tt.Tag)
            .ToList();

    }

    public List<Tarefa> ObterUsuarioPorId(int usuarioId)
    {
        return _context.Tarefas
            .Where(t => t.IdUsuario == usuarioId)
            .Include(t => t.DetalhesTarefa)
            .Include(t => t.TarefaTags)
                .ThenInclude(tt => tt.Tag)
            .ToList();
    }

    public Tarefa? ObterPorId(int id)
    {
        return _context.Tarefas
            .Include(t => t.Usuario)
            .Include(t => t.DetalhesTarefa)
            .Include(t => t.TarefaTags)
                .ThenInclude(tt => tt.Tag)
            .FirstOrDefault(t => t.Id == id);
    }

    public Tarefa Adicionar(Tarefa novaTarefa)
    {
        _context.Tarefas.Add(novaTarefa);
        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            var details = ex.InnerException?.Message ?? ex.Message;
            throw new Exception($"Erro ao salvar Tarefa: {details}");
        }
        return novaTarefa;
    }

    public Tarefa? Atualizar(Tarefa tarefaAtualizada)
    {
        _context.Entry(tarefaAtualizada).State = EntityState.Modified;
        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            var details = ex.InnerException?.Message ?? ex.Message;
            throw new Exception($"Erro ao atualizar Tarefa: {details}");
        }
        return tarefaAtualizada;
    }

    public bool Remover(int id)
    {
        var tarefaRemover = _context.Tarefas.FirstOrDefault(t => t.Id == id);
        if (tarefaRemover == null)
            return false;

        _context.Tarefas.Remove(tarefaRemover);
        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            var details = ex.InnerException?.Message ?? ex.Message;
            throw new Exception($"Erro ao remover Tarefa: {details}");
        }
        return true;
    }

    public bool Existente(int id)
    {
        return _context.Tarefas.Any(t => t.Id == id);
    }
}
