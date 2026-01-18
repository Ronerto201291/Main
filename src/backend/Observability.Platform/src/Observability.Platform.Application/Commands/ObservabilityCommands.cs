using MediatR;
using Observability.Platform.Application.DTOs;

namespace Observability.Platform.Application.Commands;

/// <summary>
/// Command para ingestar log
/// </summary>
public class IngestLogCommand : IRequest<Guid>
{
    public string Source { get; set; } = null!;
    public string Level { get; set; } = null!;
    public string Message { get; set; } = null!;
    public string? Exception { get; set; }
    public Dictionary<string, string>? Tags { get; set; }
    public Dictionary<string, object>? ContextData { get; set; }
    public DateTime? Timestamp { get; set; }
    public int? TraceId { get; set; }
    public int? SpanId { get; set; }
}

/// <summary>
/// Command para batch ingestión de logs
/// </summary>
public class IngestLogsInBatchCommand : IRequest<int>
{
    public List<IngestLogDto> Logs { get; set; } = new();
}

/// <summary>
/// Command para ingestar métrica
/// </summary>
public class IngestMetricCommand : IRequest<Guid>
{
    public string Name { get; set; } = null!;
    public string Type { get; set; } = null!;
    public double Value { get; set; }
    public string Unit { get; set; } = null!;
    public string Source { get; set; } = null!;
    public Dictionary<string, string>? Tags { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }
    public DateTime? Timestamp { get; set; }
}

/// <summary>
/// Command para batch ingestión de métricas
/// </summary>
public class IngestMetricsInBatchCommand : IRequest<int>
{
    public List<IngestMetricDto> Metrics { get; set; } = new();
}

/// <summary>
/// Command para reportar health check
/// </summary>
public class ReportHealthCheckCommand : IRequest<Unit>
{
    public Guid HealthCheckId { get; set; }
    public string Status { get; set; } = null!;
    public long ResponseTimeMs { get; set; }
    public string? Details { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }
}

/// <summary>
/// Command para crear alerta
/// </summary>
public class CreateAlertCommand : IRequest<Guid>
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Severity { get; set; } = null!;
    public string MetricName { get; set; } = null!;
    public string Operator { get; set; } = null!;
    public double Threshold { get; set; }
    public int EvaluationIntervalSeconds { get; set; }
    public int DatapointsToAlarm { get; set; }
    public bool EmailNotification { get; set; }
    public bool SlackNotification { get; set; }
    public bool TeamsNotification { get; set; }
    public string? WebhookUrl { get; set; }
}

/// <summary>
/// Command para disparar alerta
/// </summary>
public class TriggerAlertCommand : IRequest<Unit>
{
    public Guid AlertId { get; set; }
    public string Reason { get; set; } = null!;
}

/// <summary>
/// Command para reconocer alerta
/// </summary>
public class AcknowledgeAlertCommand : IRequest<Unit>
{
    public Guid AlertId { get; set; }
    public string AcknowledgedBy { get; set; } = null!;
}

/// <summary>
/// Command para resolver alerta
/// </summary>
public class ResolveAlertCommand : IRequest<Unit>
{
    public Guid AlertId { get; set; }
}

/// <summary>
/// Command para desactivar alerta
/// </summary>
public class DeactivateAlertCommand : IRequest<Unit>
{
    public Guid AlertId { get; set; }
}

/// <summary>
/// Command para reactivar alerta
/// </summary>
public class ReactivateAlertCommand : IRequest<Unit>
{
    public Guid AlertId { get; set; }
}

/// <summary>
/// Command para crear health check
/// </summary>
public class CreateHealthCheckCommand : IRequest<Guid>
{
    public string ServiceName { get; set; } = null!;
    public string Endpoint { get; set; } = null!;
}

/// <summary>
/// Command para ejecutar health checks
/// </summary>
public class ExecuteHealthChecksCommand : IRequest<int>
{
}

/// <summary>
/// Command para evaluar alertas
/// </summary>
public class EvaluateAlertsCommand : IRequest<int>
{
}
