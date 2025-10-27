using System;
using AutoMapper;
using GerenciadorTarefasApi.Entities;
using GerenciadorTarefasApi.Infra.DTOs;

namespace GerenciadorTarefasApi.Services;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Usuario mappings
        CreateMap<Usuario, UsuarioDto>();
        CreateMap<CriarUsuarioDto, Usuario>();
        CreateMap<AtualizarUsuarioDto, Usuario>();

        // Tarefa mappings
        CreateMap<Tarefa, TarefaDto>()
            .ForMember(dest => dest.NomeUsuario, opt => opt.MapFrom(src => src.Usuario.Nome))
            .ForMember(dest => dest.Tags, opt => opt.MapFrom(src => src.TarefaTags.Select(tt => tt.Tag.NomeTag).ToList()))
            .ForMember(dest => dest.Detalhes, opt => opt.MapFrom(src => src.DetalhesTarefa));
        CreateMap<CriarTarefaDto, Tarefa>()
            .ForMember(dest => dest.TarefaTags, opt => opt.MapFrom(src =>
                src.IdTag != null ? src.IdTag.Select(id => new TarefaTag { IdTag = id }).ToList() : null));
        CreateMap<AtualizarTarefaDto, Tarefa>();

        // DetalhesTarefa mappings
        CreateMap<DetalhesTarefa, DetalhesTarefaDto>();
        CreateMap<CriarDetalhesTarefaDto, DetalhesTarefa>();

        // Tag mappings
        CreateMap<Tag, TagDto>()
            .ForMember(dest => dest.Nome, opt => opt.MapFrom(src => src.NomeTag));
        CreateMap<CriarTagDto, Tag>()
            .ForMember(dest => dest.NomeTag, opt => opt.MapFrom(src => src.Nome));
    }
}
