using GerenciadorTarefasApi.Infra.DTOs;

namespace GerenciadorTarefasApi.Services.Interfaces
{
    public interface ITagService
    {
        List<TagDto> ObterTodos();
        TagDto ObterPorId(int id);
        TagDto Adicionar(CriarTagDto tagDto);
        TagDto Atualizar(int id, CriarTagDto tagDto);
        bool Remover(int id);
    }
}