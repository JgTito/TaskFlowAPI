namespace TaskFlowAPI.Utilidades;

using AutoMapper;
using TaskFlowAPI.DTOs.Estado;
using TaskFlowAPI.DTOs.Prioridad;
using TaskFlowAPI.DTOs.Tarea;
using TaskFlowAPI.Models;

public class AutoMapperProfiles : Profile
{
    public AutoMapperProfiles()
    {
        ConfigurarMapeoTareas();
    }

    private void ConfigurarMapeoTareas()
    {
        CreateMap<TareaCreateDto, Tarea>();

        CreateMap<TareaEditDto, Tarea>();

        CreateMap<Tarea,TareaPadreInfoDto>();
  
        CreateMap<Tarea, TareaPadreDto>()
            .ForMember(dest => dest.EstadoNombre,
                opt => opt.MapFrom(src => src.IdEstadoTareaNavigation.Nombre))
            .ForMember(dest => dest.PrioridadNombre,
                opt => opt.MapFrom(src => src.IdPrioridadTareaNavigation.Nombre));

        CreateMap<Tarea, TareaSubTareaDto>()
            .ForMember(dest => dest.EstadoNombre,
                opt => opt.MapFrom(src => src.IdEstadoTareaNavigation.Nombre))
            .ForMember(dest => dest.PrioridadNombre,
                opt => opt.MapFrom(src => src.IdPrioridadTareaNavigation.Nombre));

        CreateMap<Tarea, TareaInfoDto>()
            .ForMember(dest => dest.EstadoNombre,
                opt => opt.MapFrom(src => src.IdEstadoTareaNavigation.Nombre))
            .ForMember(dest => dest.PrioridadNombre,
                opt => opt.MapFrom(src => src.IdPrioridadTareaNavigation.Nombre))
            .ForMember(dest => dest.TareaPadre,
                opt => opt.MapFrom(src => src.IdTareaPadreNavigation))
            .ForMember(dest => dest.SubTareas,
                opt => opt.MapFrom(src => src.InverseIdTareaPadreNavigation));

        CreateMap<EstadoTareaDto, EstadoTarea>();
        CreateMap<EstadoTarea, EstadoTareaDto>();

        CreateMap<PrioridadTareaDto, PrioridadTarea>();
        CreateMap<PrioridadTarea, PrioridadTareaDto>();
    }
}