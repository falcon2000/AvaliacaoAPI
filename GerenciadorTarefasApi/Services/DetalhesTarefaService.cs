using AutoMapper;
using GerenciadorTarefasApi.Entities;
using GerenciadorTarefasApi.Infra.DTOs;
using GerenciadorTarefasApi.Infra.Repositories.Interfaces;
using GerenciadorTarefasApi.Services.Interfaces;

namespace GerenciadorTarefasApi.Services
{
    public class DetalhesTarefaService : IDetalhesTarefaService
    {
        private readonly IDetalhesTarefaRepository _detalhesTarefaRepository;
        private readonly ITarefaRepository _tarefaRepository;
        private readonly IMapper _mapper;

        public DetalhesTarefaService(IDetalhesTarefaRepository detalhesTarefaRepository,
                                    ITarefaRepository tarefaRepository,
                                    IMapper mapper)
        {
            _detalhesTarefaRepository = detalhesTarefaRepository;
            _tarefaRepository = tarefaRepository;
            _mapper = mapper;
        }

        public DetalhesTarefaDto ObterPorId(int tarefaId)
        {
            var detalhes = _detalhesTarefaRepository.ObterPorId(tarefaId);
            return _mapper.Map<DetalhesTarefaDto>(detalhes);
        }

        public DetalhesTarefaDto Adicionar(int tarefaId, CriarDetalhesTarefaDto detalhesTarefaDto)
        {
            // Verificar se a tarefa existe
            var tarefaExiste = _tarefaRepository.Existente(tarefaId);
            if (!tarefaExiste)
                throw new Exception($"Tarefa com ID {tarefaId} não encontrada");

            // Verificar se já existem detalhes para esta tarefa
            var detalhesExistentes = _detalhesTarefaRepository.ObterPorId(tarefaId);
            if (detalhesExistentes != null)
                throw new Exception($"Já existem detalhes para a tarefa com ID {tarefaId}");

            var detalhes = _mapper.Map<DetalhesTarefa>(detalhesTarefaDto);
            detalhes.IdTarefa = tarefaId;
            var novosDetalhes = _detalhesTarefaRepository.Adicionar(detalhes);
            return _mapper.Map<DetalhesTarefaDto>(novosDetalhes);
        }

        public DetalhesTarefaDto Atualizar(int tarefaId, CriarDetalhesTarefaDto detalhesTarefaDto)
        {
            var detalhesExistente = _detalhesTarefaRepository.ObterPorId(tarefaId);
            if (detalhesExistente == null)
                throw new Exception($"Detalhes para tarefa com ID {tarefaId} não encontrados");

            _mapper.Map(detalhesTarefaDto, detalhesExistente);
            detalhesExistente.IdTarefa = tarefaId;

            var detalhesAtualizados = _detalhesTarefaRepository.Atualizar(detalhesExistente);
            return _mapper.Map<DetalhesTarefaDto>(detalhesAtualizados);
        }

        public bool Remover(int tarefaId)
        {
            return _detalhesTarefaRepository.Remover(tarefaId);
        }
    }
}