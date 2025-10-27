using AutoMapper;
using GerenciadorTarefasApi.Entities;
using GerenciadorTarefasApi.Infra.DTOs;
using GerenciadorTarefasApi.Infra.Repositories.Interfaces;
using GerenciadorTarefasApi.Services.Interfaces;

namespace GerenciadorTarefasApi.Services
{
    public class TagService : ITagService
    {
        private readonly ITagRepository _tagRepository;
        private readonly IMapper _mapper;

        public TagService(ITagRepository tagRepository, IMapper mapper)
        {
            _tagRepository = tagRepository;
            _mapper = mapper;
        }

        public List<TagDto> ObterTodos()
        {
            var tags = _tagRepository.ObterTodos();
            return _mapper.Map<List<TagDto>>(tags);
        }

        public TagDto ObterPorId(int id)
        {
            var tag = _tagRepository.ObterPorId(id);
            return _mapper.Map<TagDto>(tag);
        }

        public TagDto Adicionar(CriarTagDto tagDto)
        {
            var tag = _mapper.Map<Tag>(tagDto);
            var novaTag = _tagRepository.Adicionar(tag);
            return _mapper.Map<TagDto>(novaTag);
        }

        public TagDto Atualizar(int id, CriarTagDto tagDto)
        {
            var tagExistente = _tagRepository.ObterPorId(id);
            if (tagExistente == null)
                throw new Exception($"Tag com ID {id} não encontrada");

            _mapper.Map(tagDto, tagExistente);
            tagExistente.IdTag = id;

            var tagAtualizada = _tagRepository.Atualizar(tagExistente);
            return _mapper.Map<TagDto>(tagAtualizada);
        }

        public bool Remover(int id)
        {
            return _tagRepository.Remover(id);
        }
    }
}