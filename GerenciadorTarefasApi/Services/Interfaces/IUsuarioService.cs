using GerenciadorTarefasApi.Infra.DTOs;

namespace GerenciadorTarefasApi.Services.Interfaces;

public interface IUsuarioService
{
    List<UsuarioDto> ObterTodos();
    UsuarioDto ObterPorId(int id);
    UsuarioDto Adicionar(CriarUsuarioDto usuarioDto);
    UsuarioDto Atualizar(int id, AtualizarUsuarioDto usuarioDto);
    bool Remover(int id);
}
