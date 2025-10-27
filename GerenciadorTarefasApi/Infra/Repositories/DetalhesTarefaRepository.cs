using GerenciadorTarefasApi.Entities;
using GerenciadorTarefasApi.Infra.Context;
using GerenciadorTarefasApi.Infra.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorTarefasApi.Infra.Repositories;
public class DetalhesTarefaRepository : IDetalhesTarefaRepository
{
    private readonly TarefaContext _context;

    public DetalhesTarefaRepository(TarefaContext context)
    {
        _context = context;
    }

    public DetalhesTarefa ObterPorId(int tarefaId)
    {
        return _context.DetalhesTarefas.Find(tarefaId);
    }

    public DetalhesTarefa Adicionar(DetalhesTarefa detalhesTarefa)
    {
        _context.DetalhesTarefas.Add(detalhesTarefa);
        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            var details = ex.InnerException?.Message ?? ex.Message;
            throw new Exception($"Erro ao salvar DetalhesTarefa: {details}");
        }
        return detalhesTarefa;
    }

    public DetalhesTarefa Atualizar(DetalhesTarefa detalhesTarefa)
    {
        _context.Entry(detalhesTarefa).State = EntityState.Modified;
        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            var details = ex.InnerException?.Message ?? ex.Message;
            throw new Exception($"Erro ao atualizar DetalhesTarefa: {details}");
        }
        return detalhesTarefa;
    }

    public bool Remover(int tarefaId)
    {
        var detalhesTarefa = _context.DetalhesTarefas.Find(tarefaId);
        if (detalhesTarefa == null)
            return false;

        _context.DetalhesTarefas.Remove(detalhesTarefa);
        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            var details = ex.InnerException?.Message ?? ex.Message;
            throw new Exception($"Erro ao remover DetalhesTarefa: {details}");
        }
        return true;
    }

    public bool Existente(int tarefaId)
    {
        return _context.DetalhesTarefas.Any(d => d.IdTarefa == tarefaId);
    }
}
