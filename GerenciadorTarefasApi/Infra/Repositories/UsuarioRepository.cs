using System;
using GerenciadorTarefasApi.Entities;
using GerenciadorTarefasApi.Infra.Context;
using GerenciadorTarefasApi.Infra.Repositories.Interfaces;

namespace GerenciadorTarefasApi.Infra.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly TarefaContext _context;

    public UsuarioRepository(TarefaContext context)
    {
        _context = context;
    }

    public List<Usuario> ObterTodos()
    {
        return _context.Usuarios.ToList();
    }

    public Usuario? ObterPorId(int id)
    {
        return _context.Usuarios.FirstOrDefault(u => u.Id == id);
    }

    public Usuario Adicionar(Usuario novoUsuario)
    {
        _context.Usuarios.Add(novoUsuario);
        _context.SaveChanges();
        return novoUsuario;
    }

    public Usuario Atualizar(Usuario usuarioAtualizado)
    {
        _context.Usuarios.Update(usuarioAtualizado);
        _context.SaveChanges();
        return usuarioAtualizado;
    }

    public bool Remover(int id)
    {
        var usuarioRemover = _context.Usuarios.FirstOrDefault(u => u.Id == id);
        if (usuarioRemover == null)
            return false;

        _context.Usuarios.Remove(usuarioRemover);
        _context.SaveChanges();
        return true;
    }
    public bool Existente(int id)
    {
        return _context.Usuarios.Any(u => u.Id == id);
    }

}
