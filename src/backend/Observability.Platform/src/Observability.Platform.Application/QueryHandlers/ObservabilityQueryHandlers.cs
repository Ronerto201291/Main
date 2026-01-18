using MediatR;
using Observability.Platform.Application.DTOs;
using Observability.Platform.Application.Queries;
using Observability.Platform.Domain.Repositories;

namespace Observability.Platform.Application.QueryHandlers;

/// <summary>
/// Mapper de funciones de apoyo
/// </summary>
internal static class MapperExtensions
{
    public static LogResponseDto ToLogResponseDto(Domain.Aggregates.LogAggregate log)
    {
        return new LogResponseDto
        {
            Id = log.Id,
            Source = log.Source,
            Level = log.Level.Value,
            Message = log.Message,
            Exception = log.Exception,
            Tags = log.Tags.Values.ToDictionary(x => x.Key, x => x.Value),
            Timestamp = log.Timestamp,
            CreatedAt = log.CreatedAt
        };
    }

    public static MetricResponseDto ToMetricResponseDto(Domain.Aggregates.MetricAggregate metric)
    {
        return new MetricResponseDto
        {
            Id = metric.Id,
            Name = metric.Name,
            Type = metric.Type.Value,
            Value = metric.Value,
            Unit = metric.Unit,
            Source = metric.Source,
            Tags = metric.Tags.Values.ToDictionary(x => x.Key, x => x.Value),
            Timestamp = metric.Timestamp,
            CreatedAt = metric.CreatedAt
        };
    }

    public static HealthCheckDto ToHealthCheckDto(Domain.Aggregates.HealthCheckAggregate hc)
    {
        return new HealthCheckDto
        {
            Id = hc.Id,
            ServiceName = hc.ServiceName,
            Endpoint = hc.Endpoint,
            Status = hc.Status.Value,
            ResponseTimeMs = hc.ResponseTimeMs,
            Details = hc.Details,
            LastCheckTime = hc.LastCheckTime,
            ConsecutiveFailures = hc.ConsecutiveFailures
        };
    }

    public static AlertDto ToAlertDto(Domain.Aggregates.AlertAggregate alert)
    {
        return new AlertDto
        {
            Id = alert.Id,
            Name = alert.Name,
            Description = alert.Description,
            Severity = alert.Severity.Value,
            IsActive = alert.IsActive,
            Status = alert.Status.ToString(),
            LastTriggeredAt = alert.LastTriggeredAt,
            TriggeredCount = alert.TriggeredCount,
            CreatedAt = alert.CreatedAt
        };
    }
}

/// <summary>
/// Handler para GetLogByIdQuery
/// </summary>
public class GetLogByIdQueryHandler : IRequestHandler<GetLogByIdQuery, LogResponseDto?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetLogByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<LogResponseDto?> Handle(GetLogByIdQuery request, CancellationToken cancellationToken)
    {
        var log = await _unitOfWork.LogRepository.GetByIdAsync(request.Id);
        return log?.ToLogResponseDto();
    }
}

/// <summary>
/// Handler para GetLogsBySourceQuery
/// </summary>
public class GetLogsBySourceQueryHandler : IRequestHandler<GetLogsBySourceQuery, PaginatedDto<LogResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetLogsBySourceQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PaginatedDto<LogResponseDto>> Handle(GetLogsBySourceQuery request, CancellationToken cancellationToken)
    {
        var logs = (await _unitOfWork.LogRepository.GetBySourceAsync(request.Source)).ToList();
        var totalCount = logs.Count;
        var paginatedLogs = logs
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(l => l.ToLogResponseDto())
            .ToList();

        return new PaginatedDto<LogResponseDto>
        {
            Items = paginatedLogs,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }
}

/// <summary>
/// Handler para GetLogsByLevelQuery
/// </summary>
public class GetLogsByLevelQueryHandler : IRequestHandler<GetLogsByLevelQuery, PaginatedDto<LogResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetLogsByLevelQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PaginatedDto<LogResponseDto>> Handle(GetLogsByLevelQuery request, CancellationToken cancellationToken)
    {
        var logs = (await _unitOfWork.LogRepository.GetByLevelAsync(request.Level)).ToList();
        var totalCount = logs.Count;
        var paginatedLogs = logs
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(l => l.ToLogResponseDto())
            .ToList();

        return new PaginatedDto<LogResponseDto>
        {
            Items = paginatedLogs,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }
}

/// <summary>
/// Handler para GetMetricByIdQuery
/// </summary>
public class GetMetricByIdQueryHandler : IRequestHandler<GetMetricByIdQuery, MetricResponseDto?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetMetricByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<MetricResponseDto?> Handle(GetMetricByIdQuery request, CancellationToken cancellationToken)
    {
        var metric = await _unitOfWork.MetricRepository.GetByIdAsync(request.Id);
        return metric?.ToMetricResponseDto();
    }
}

/// <summary>
/// Handler para GetMetricsByNameQuery
/// </summary>
public class GetMetricsByNameQueryHandler : IRequestHandler<GetMetricsByNameQuery, PaginatedDto<MetricResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetMetricsByNameQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PaginatedDto<MetricResponseDto>> Handle(GetMetricsByNameQuery request, CancellationToken cancellationToken)
    {
        var metrics = (await _unitOfWork.MetricRepository.GetByNameAsync(request.Name)).ToList();
        var totalCount = metrics.Count;
        var paginatedMetrics = metrics
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(m => m.ToMetricResponseDto())
            .ToList();

        return new PaginatedDto<MetricResponseDto>
        {
            Items = paginatedMetrics,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }
}

/// <summary>
/// Handler para GetAllHealthChecksQuery
/// </summary>
public class GetAllHealthChecksQueryHandler : IRequestHandler<GetAllHealthChecksQuery, List<HealthCheckDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllHealthChecksQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<HealthCheckDto>> Handle(GetAllHealthChecksQuery request, CancellationToken cancellationToken)
    {
        var healthChecks = await _unitOfWork.HealthCheckRepository.GetAllAsync();
        return healthChecks.Select(hc => hc.ToHealthCheckDto()).ToList();
    }
}

/// <summary>
/// Handler para GetUnhealthyServicesQuery
/// </summary>
public class GetUnhealthyServicesQueryHandler : IRequestHandler<GetUnhealthyServicesQuery, List<HealthCheckDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetUnhealthyServicesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<HealthCheckDto>> Handle(GetUnhealthyServicesQuery request, CancellationToken cancellationToken)
    {
        var healthChecks = await _unitOfWork.HealthCheckRepository.GetUnhealthyAsync();
        return healthChecks.Select(hc => hc.ToHealthCheckDto()).ToList();
    }
}

/// <summary>
/// Handler para GetActiveAlertsQuery
/// </summary>
public class GetActiveAlertsQueryHandler : IRequestHandler<GetActiveAlertsQuery, List<AlertDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetActiveAlertsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<AlertDto>> Handle(GetActiveAlertsQuery request, CancellationToken cancellationToken)
    {
        var alerts = await _unitOfWork.AlertRepository.GetActiveAlertsAsync();
        return alerts.Select(a => a.ToAlertDto()).ToList();
    }
}

/// <summary>
/// Handler para GetTriggeredAlertsQuery
/// </summary>
public class GetTriggeredAlertsQueryHandler : IRequestHandler<GetTriggeredAlertsQuery, List<AlertDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetTriggeredAlertsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<AlertDto>> Handle(GetTriggeredAlertsQuery request, CancellationToken cancellationToken)
    {
        var alerts = await _unitOfWork.AlertRepository.GetTriggeredAlertsAsync();
        return alerts.Select(a => a.ToAlertDto()).ToList();
    }
}

/// <summary>
/// Handler para GetAlertByIdQuery
/// </summary>
public class GetAlertByIdQueryHandler : IRequestHandler<GetAlertByIdQuery, AlertDto?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAlertByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<AlertDto?> Handle(GetAlertByIdQuery request, CancellationToken cancellationToken)
    {
        var alert = await _unitOfWork.AlertRepository.GetByIdAsync(request.Id);
        return alert?.ToAlertDto();
    }
}

/// <summary>
/// Handler para GetDashboardStatsQuery
/// </summary>
public class GetDashboardStatsQueryHandler : IRequestHandler<GetDashboardStatsQuery, DashboardStatsDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetDashboardStatsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<DashboardStatsDto> Handle(GetDashboardStatsQuery request, CancellationToken cancellationToken)
    {
        // Obtener datos generales
        var healthChecks = await _unitOfWork.HealthCheckRepository.GetAllAsync();
        var alerts = await _unitOfWork.AlertRepository.GetActiveAlertsAsync();
        var triggeredAlerts = await _unitOfWork.AlertRepository.GetTriggeredAlertsAsync();

        var stats = new DashboardStatsDto
        {
            HealthyServices = healthChecks.Count(hc => hc.Status.Value == "Healthy"),
            UnhealthyServices = healthChecks.Count(hc => hc.Status.Value != "Healthy"),
            ActiveAlerts = alerts.Count(),
            TriggeredAlerts = triggeredAlerts.Count(),
            LogsByLevel = new Dictionary<string, long>(),
            TopMetrics = new List<MetricSummaryDto>()
        };

        return stats;
    }
}
