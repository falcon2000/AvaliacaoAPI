using GerenciadorTarefasApi.Infra.DTOs;

namespace GerenciadorTarefasApi.Services.Interfaces;

public interface ITarefaService
{
    List<TarefaDto> ObterTodos();
    TarefaDto ObterPorId(int id);
    TarefaDto Adicionar(CriarTarefaDto TarefaDto);
    TarefaDto Atualizar(int id, AtualizarTarefaDto tarefaDto);
    bool Remover(int id);
    List<TarefaDto> ObterUsuarioPorId(int usuarioId);
}
