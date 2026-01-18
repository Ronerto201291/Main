using MediatR;
using Observability.Platform.Application.DTOs;

namespace Observability.Platform.Application.Queries;

/// <summary>
/// Query para obtener log por ID
/// </summary>
public class GetLogByIdQuery : IRequest<LogResponseDto?>
{
    public Guid Id { get; set; }

    public GetLogByIdQuery(Guid id) => Id = id;
}

/// <summary>
/// Query para obtener logs por fuente
/// </summary>
public class GetLogsBySourceQuery : IRequest<PaginatedDto<LogResponseDto>>
{
    public string Source { get; set; } = null!;
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 100;
}

/// <summary>
/// Query para obtener logs por nivel
/// </summary>
public class GetLogsByLevelQuery : IRequest<PaginatedDto<LogResponseDto>>
{
    public string Level { get; set; } = null!;
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 100;
}

/// <summary>
/// Query para obtener logs por rango de fechas
/// </summary>
public class GetLogsByDateRangeQuery : IRequest<PaginatedDto<LogResponseDto>>
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 100;
}

/// <summary>
/// Query para búsqueda avanzada de logs
/// </summary>
public class SearchLogsQuery : IRequest<PaginatedDto<LogResponseDto>>
{
    public string? SearchTerm { get; set; }
    public string? Level { get; set; }
    public string? Source { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 100;
}

/// <summary>
/// Query para obtener métrica por ID
/// </summary>
public class GetMetricByIdQuery : IRequest<MetricResponseDto?>
{
    public Guid Id { get; set; }

    public GetMetricByIdQuery(Guid id) => Id = id;
}

/// <summary>
/// Query para obtener métricas por nombre
/// </summary>
public class GetMetricsByNameQuery : IRequest<PaginatedDto<MetricResponseDto>>
{
    public string Name { get; set; } = null!;
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 100;
}

/// <summary>
/// Query para obtener últimas métricas
/// </summary>
public class GetLatestMetricsQuery : IRequest<List<MetricResponseDto>>
{
    public int Limit { get; set; } = 10;
}

/// <summary>
/// Query para obtener métricas por rango de fechas
/// </summary>
public class GetMetricsByDateRangeQuery : IRequest<PaginatedDto<MetricResponseDto>>
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Name { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 100;
}

/// <summary>
/// Query para obtener health check por ID
/// </summary>
public class GetHealthCheckByIdQuery : IRequest<HealthCheckDto?>
{
    public Guid Id { get; set; }

    public GetHealthCheckByIdQuery(Guid id) => Id = id;
}

/// <summary>
/// Query para obtener health check por nombre de servicio
/// </summary>
public class GetHealthCheckByServiceQuery : IRequest<HealthCheckDto?>
{
    public string ServiceName { get; set; } = null!;
}

/// <summary>
/// Query para obtener todos los health checks
/// </summary>
public class GetAllHealthChecksQuery : IRequest<List<HealthCheckDto>>
{
}

/// <summary>
/// Query para obtener health checks no saludables
/// </summary>
public class GetUnhealthyServicesQuery : IRequest<List<HealthCheckDto>>
{
}

/// <summary>
/// Query para obtener alertas activas
/// </summary>
public class GetActiveAlertsQuery : IRequest<List<AlertDto>>
{
}

/// <summary>
/// Query para obtener alertas disparadas
/// </summary>
public class GetTriggeredAlertsQuery : IRequest<List<AlertDto>>
{
}

/// <summary>
/// Query para obtener alertas por severidad
/// </summary>
public class GetAlertsBySeverityQuery : IRequest<List<AlertDto>>
{
    public string Severity { get; set; } = null!;
}

/// <summary>
/// Query para obtener alerta por ID
/// </summary>
public class GetAlertByIdQuery : IRequest<AlertDto?>
{
    public Guid Id { get; set; }

    public GetAlertByIdQuery(Guid id) => Id = id;
}

/// <summary>
/// Query para obtener alerta por nombre
/// </summary>
public class GetAlertByNameQuery : IRequest<AlertDto?>
{
    public string Name { get; set; } = null!;
}

/// <summary>
/// Query para obtener estadísticas del dashboard
/// </summary>
public class GetDashboardStatsQuery : IRequest<DashboardStatsDto>
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}

/// <summary>
/// Query para obtener logs por categoría
/// </summary>
public class GetLogStatsQuery : IRequest<Dictionary<string, long>>
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
