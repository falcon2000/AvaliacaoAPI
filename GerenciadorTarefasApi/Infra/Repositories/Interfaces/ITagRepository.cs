using GerenciadorTarefasApi.Entities;

namespace GerenciadorTarefasApi.Infra.Repositories.Interfaces;
public interface ITagRepository
{
    List<Tag> ObterTodos();
    Tag ObterPorId(int id);
    Tag Adicionar(Tag tag);
    Tag Atualizar(Tag tag);
    bool Remover(int id);
    bool Existente(int id);
}
