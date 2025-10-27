using GerenciadorTarefasApi.Infra.DTOs;

namespace GerenciadorTarefasApi.Services.Interfaces;
public interface IDetalhesTarefaService
{
    DetalhesTarefaDto ObterPorId(int tarefaId);
    DetalhesTarefaDto Adicionar(int tarefaId, CriarDetalhesTarefaDto detalhesTarefaDto);
    DetalhesTarefaDto Atualizar(int tarefaId, CriarDetalhesTarefaDto detalhesTarefaDto);
    bool Remover(int tarefaId);
}
