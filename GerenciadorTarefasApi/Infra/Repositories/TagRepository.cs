using GerenciadorTarefasApi.Entities;
using GerenciadorTarefasApi.Infra.Context;
using GerenciadorTarefasApi.Infra.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorTarefasApi.Infra.Repositories;

public class TagRepository : ITagRepository
{
    private readonly TarefaContext _context;

    public TagRepository(TarefaContext context)
    {
        _context = context;
    }

    public List<Tag> ObterTodos()
    {
        return _context.Tags.ToList();
    }

    public Tag ObterPorId(int id)
    {
        return _context.Tags.Find(id);
    }

    public Tag Adicionar(Tag tag)
    {
        _context.Tags.Add(tag);
        _context.SaveChanges();
        return tag;
    }

    public Tag Atualizar(Tag tag)
    {
        _context.Entry(tag).State = EntityState.Modified;
        _context.SaveChanges();
        return tag;
    }

    public bool Remover(int id)
    {
        var tag = _context.Tags.Find(id);
        if (tag == null)
            return false;

        _context.Tags.Remove(tag);
        _context.SaveChanges();
        return true;
    }

    public bool Existente(int id)
    {
        return _context.Tags.Any(t => t.IdTag == id);
    }
}
