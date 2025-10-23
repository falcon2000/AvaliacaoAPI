using System;
using AutoMapper;
using GerenciadorTarefasApi.Entities;
using GerenciadorTarefasApi.Infra.DTOs;
using GerenciadorTarefasApi.Infra.Repositories.Interfaces;
using GerenciadorTarefasApi.Services.Interfaces;

namespace GerenciadorTarefasApi.Services;

public class TarefaService : ITarefaService
{
        private readonly ITarefaRepository _tarefaRepository;
        private readonly IMapper _mapper;

        public TarefaService(ITarefaRepository tarefaRepository, IMapper mapper)
        {
            _tarefaRepository = tarefaRepository;
            _mapper = mapper;
        }

        public List<Tarefa> ObterTodos()
        {
            return _tarefaRepository.ObterTodos().ToList();
        }

        public CriarTarefaDto Adicionar(CriarTarefaDto tarefaDto)
        {
            var tarefa = _mapper.Map<Tarefa>(tarefaDto);
            var novaTarefa = _tarefaRepository.Adicionar(tarefa);
            return _mapper.Map<CriarTarefaDto>(tarefa);
        }

    List<Tarefa> ITarefaService.ObterTodos()
    {
        throw new NotImplementedException();
    }
}
