using AutoMapper;
using GerenciadorTarefasApi.Entities;
using GerenciadorTarefasApi.Infra.DTOs;
using GerenciadorTarefasApi.Infra.Repositories.Interfaces;
using GerenciadorTarefasApi.Services.Interfaces;

namespace GerenciadorTarefasApi.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IMapper _mapper;

        public UsuarioService(IUsuarioRepository usuarioRepository, IMapper mapper)
        {
            _usuarioRepository = usuarioRepository;
            _mapper = mapper;
        }

        public List<UsuarioDto> ObterTodos()
        {
            var usuarios = _usuarioRepository.ObterTodos();
            return _mapper.Map<List<UsuarioDto>>(usuarios);
        }

        public UsuarioDto ObterPorId(int id)
        {
            var usuario = _usuarioRepository.ObterPorId(id);
            return _mapper.Map<UsuarioDto>(usuario);
        }

        public UsuarioDto Adicionar(CriarUsuarioDto usuarioDto)
        {
            var usuario = _mapper.Map<Usuario>(usuarioDto);
            _usuarioRepository.Adicionar(usuario);
            return _mapper.Map<UsuarioDto>(usuario);
        }

        public UsuarioDto Atualizar(int id, AtualizarUsuarioDto usuarioDto)
        {
            var usuario = _usuarioRepository.ObterPorId(id);
            if (usuario == null)
                return null;

            _mapper.Map(usuarioDto, usuario);
            _usuarioRepository.Atualizar(usuario);
            return _mapper.Map<UsuarioDto>(usuario);
        }

        public bool Remover(int id)
        {
            return _usuarioRepository.Remover(id);
        }
    }
}