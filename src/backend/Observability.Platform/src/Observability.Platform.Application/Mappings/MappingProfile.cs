using AutoMapper;
using Observability.Platform.Application.Commands;
using Observability.Platform.Application.DTOs;
using Observability.Platform.Domain.Aggregates;

namespace Observability.Platform.Application.Mappings;

/// <summary>
/// AutoMapper profiles para la aplicación
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Command to DTO
        CreateMap<IngestLogCommand, IngestLogDto>();
        CreateMap<IngestMetricCommand, IngestMetricDto>();
        CreateMap<CreateAlertCommand, CreateAlertDto>();

        // DTO to Command
        CreateMap<IngestLogDto, IngestLogCommand>();
        CreateMap<IngestMetricDto, IngestMetricCommand>();
        CreateMap<CreateAlertDto, CreateAlertCommand>();

        // Domain to DTO
        CreateMap<LogAggregate, LogResponseDto>()
            .ForMember(dest => dest.Level, opt => opt.MapFrom(src => src.Level.Value));

        CreateMap<MetricAggregate, MetricResponseDto>()
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.Value));

        CreateMap<HealthCheckAggregate, HealthCheckDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.Value));

        CreateMap<AlertAggregate, AlertDto>()
            .ForMember(dest => dest.Severity, opt => opt.MapFrom(src => src.Severity.Value))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
    }
}
