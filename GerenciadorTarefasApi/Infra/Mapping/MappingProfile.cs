using System;
using AutoMapper;
using GerenciadorTarefasApi.Entities;
using GerenciadorTarefasApi.Infra.DTOs;

namespace GerenciadorTarefasApi.Services;

public class MappingProfile : Profile
{
  public MappingProfile()
  {
    CreateMap<Tarefa, TarefaDto>();
    CreateMap<CriarTarefaDto, Tarefa>();    
  }  

}
