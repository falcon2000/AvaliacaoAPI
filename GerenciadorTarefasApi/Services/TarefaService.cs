using AutoMapper;
using GerenciadorTarefasApi.Entities;
using GerenciadorTarefasApi.Infra.DTOs;
using GerenciadorTarefasApi.Infra.Repositories.Interfaces;
using GerenciadorTarefasApi.Services.Interfaces;

namespace GerenciadorTarefasApi.Services
{
    public class TarefaService : ITarefaService
    {
        private readonly ITarefaRepository _tarefaRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly ITagRepository _tagRepository;
        private readonly IDetalhesTarefaRepository _detalhesRepository;
        private readonly IMapper _mapper;

        public TarefaService(ITarefaRepository tarefaRepository, IUsuarioRepository usuarioRepository, ITagRepository tagRepository, IDetalhesTarefaRepository detalhesRepository, IMapper mapper)
        {
            _tarefaRepository = tarefaRepository;
            _usuarioRepository = usuarioRepository;
            _tagRepository = tagRepository;
            _detalhesRepository = detalhesRepository;
            _mapper = mapper;
        }

        public List<TarefaDto> ObterTodos()
        {
            var tarefas = _tarefaRepository.ObterTodos();
            return _mapper.Map<List<TarefaDto>>(tarefas);
        }

        public List<TarefaDto> ObterUsuarioPorId(int usuarioId)
        {
            var tarefas = _tarefaRepository.ObterUsuarioPorId(usuarioId);
            return _mapper.Map<List<TarefaDto>>(tarefas);
        }

        public TarefaDto ObterPorId(int id)
        {
            var tarefa = _tarefaRepository.ObterPorId(id);
            return _mapper.Map<TarefaDto>(tarefa);
        }

        public TarefaDto Adicionar(CriarTarefaDto tarefaDto)
        {
            // Verificar se o usuário existe
            if (!_usuarioRepository.Existente(tarefaDto.IdUsuario))
                throw new Exception($"Usuário com ID {tarefaDto.IdUsuario} não encontrado");

            var tarefa = _mapper.Map<Tarefa>(tarefaDto);
            tarefa.DataCriacao = DateTime.UtcNow;

            // Limpar a lista de TarefaTags para evitar problemas
            tarefa.TarefaTags = new List<TarefaTag>();

            // Validar ids de tags antes de salvar para evitar violação de chave estrangeira
            var tagIds = tarefaDto.IdTag != null ? tarefaDto.IdTag.Distinct().ToList() : new List<int>();
            if (tagIds.Any())
            {
                var inexistentes = tagIds.Where(id => !_tagRepository.Existente(id)).ToList();
                if (inexistentes.Any())
                    throw new Exception($"As seguintes tags não existem: {string.Join(", ", inexistentes)}");
            }

            // Primeiro salvar a tarefa sem as tags
            var novaTarefa = _tarefaRepository.Adicionar(tarefa);

            // Depois adicionar as tags em uma operação separada
            if (tagIds.Any())
            {
                // Recarregar a tarefa para garantir que temos o ID correto
                var tarefaSalva = _tarefaRepository.ObterPorId(novaTarefa.Id);

                // Criar as relações TarefaTag com o ID da tarefa já salva
                tarefaSalva.TarefaTags = tagIds.Select(idTag => new TarefaTag
                {
                    IdTarefa = tarefaSalva.Id,
                    IdTag = idTag
                }).ToList();

                // Atualizar a tarefa com as tags
                _tarefaRepository.Atualizar(tarefaSalva);

                // Recarregar a tarefa com todas as relações
                novaTarefa = _tarefaRepository.ObterPorId(novaTarefa.Id);
            }

            // Se vierem detalhes no DTO, criar/atualizar os detalhes 1:1
            if (tarefaDto.Detalhes != null)
            {
                var detalhesEntity = _mapper.Map<DetalhesTarefa>(tarefaDto.Detalhes);
                detalhesEntity.IdTarefa = novaTarefa.Id;
                // Se já existir, atualiza; senão, adiciona
                var existentes = _detalhesRepository.ObterPorId(novaTarefa.Id);
                if (existentes == null)
                    _detalhesRepository.Adicionar(detalhesEntity);
                else
                {
                    _mapper.Map(tarefaDto.Detalhes, existentes);
                    existentes.IdTarefa = novaTarefa.Id;
                    _detalhesRepository.Atualizar(existentes);
                }

                // Recarregar novamente para incluir detalhes na resposta
                novaTarefa = _tarefaRepository.ObterPorId(novaTarefa.Id);
            }

            return _mapper.Map<TarefaDto>(novaTarefa);
        }

        public TarefaDto Atualizar(int id, AtualizarTarefaDto tarefaDto)
        {
            var tarefaExistente = _tarefaRepository.ObterPorId(id);
            if (tarefaExistente == null)
                throw new Exception($"Tarefa com ID {id} não encontrada");

            // Manter alguns dados originais
            var dataCriacao = tarefaExistente.DataCriacao;
            var idUsuario = tarefaExistente.IdUsuario;

            // Mapear as atualizações
            _mapper.Map(tarefaDto, tarefaExistente);

            // Restaurar dados que não devem ser alterados
            tarefaExistente.Id = id;
            tarefaExistente.DataCriacao = dataCriacao;
            tarefaExistente.IdUsuario = idUsuario;

            // Se a tarefa foi marcada como concluída e não tem data de conclusão, definir agora
            if (tarefaExistente.Concluida && !tarefaExistente.DataConclusao.HasValue)
                tarefaExistente.DataConclusao = DateTime.UtcNow;

            // Se a tarefa foi desmarcada como concluída, remover a data de conclusão
            if (!tarefaExistente.Concluida)
                tarefaExistente.DataConclusao = null;

            // Sincronizar tags se o campo foi enviado (inclusive lista vazia para limpar)
            var tagsForamEnviadas = tarefaDto.IdTag != null;
            var novasTags = tagsForamEnviadas ? tarefaDto.IdTag!.Distinct().ToList() : new List<int>();
            if (tagsForamEnviadas)
            {
                if (novasTags.Any())
                {
                    var inexistentes = novasTags.Where(tid => !_tagRepository.Existente(tid)).ToList();
                    if (inexistentes.Any())
                        throw new Exception($"As seguintes tags não existem: {string.Join(", ", inexistentes)}");
                }

                if (tarefaExistente.TarefaTags == null)
                    tarefaExistente.TarefaTags = new List<TarefaTag>();

                var atuaisIds = tarefaExistente.TarefaTags.Select(tt => tt.IdTag).ToList();
                var paraRemover = tarefaExistente.TarefaTags.Where(tt => !novasTags.Contains(tt.IdTag)).ToList();
                foreach (var tt in paraRemover)
                    tarefaExistente.TarefaTags.Remove(tt);

                var paraAdicionar = novasTags.Where(nid => !atuaisIds.Contains(nid)).ToList();
                foreach (var nid in paraAdicionar)
                    tarefaExistente.TarefaTags.Add(new TarefaTag { IdTarefa = id, IdTag = nid });
            }

            var tarefaAtualizada = _tarefaRepository.Atualizar(tarefaExistente);
            tarefaAtualizada = _tarefaRepository.ObterPorId(id);
            return _mapper.Map<TarefaDto>(tarefaAtualizada);
        }

        public bool Remover(int id)
        {
            return _tarefaRepository.Remover(id);
        }
    }
}