using GerenciadorTarefasApi.Entities;

namespace GerenciadorTarefasApi.Infra.Repositories.Interfaces;
public interface IDetalhesTarefaRepository
{
    DetalhesTarefa ObterPorId(int tarefaId);
    DetalhesTarefa Adicionar(DetalhesTarefa detalhesTarefa);
    DetalhesTarefa Atualizar(DetalhesTarefa detalhesTarefa);
    bool Remover(int tarefaId);
    bool Existente(int tarefaId);
}
