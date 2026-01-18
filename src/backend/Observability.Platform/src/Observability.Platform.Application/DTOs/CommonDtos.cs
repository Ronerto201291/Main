namespace Observability.Platform.Application.DTOs;

/// <summary>
/// DTO para ingesta de logs
/// </summary>
public class IngestLogDto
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
/// DTO para respuesta de logs
/// </summary>
public class LogResponseDto
{
    public Guid Id { get; set; }
    public string Source { get; set; } = null!;
    public string Level { get; set; } = null!;
    public string Message { get; set; } = null!;
    public string? Exception { get; set; }
    public Dictionary<string, string>? Tags { get; set; }
    public DateTime Timestamp { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO para ingesta de métricas
/// </summary>
public class IngestMetricDto
{
    public string Name { get; set; } = null!;
    public string Type { get; set; } = null!; // Gauge, Counter, Histogram, Summary
    public double Value { get; set; }
    public string Unit { get; set; } = null!;
    public string Source { get; set; } = null!;
    public Dictionary<string, string>? Tags { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }
    public DateTime? Timestamp { get; set; }
}

/// <summary>
/// DTO para respuesta de métricas
/// </summary>
public class MetricResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Type { get; set; } = null!;
    public double Value { get; set; }
    public string Unit { get; set; } = null!;
    public string Source { get; set; } = null!;
    public Dictionary<string, string>? Tags { get; set; }
    public DateTime Timestamp { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO para health check
/// </summary>
public class HealthCheckDto
{
    public Guid Id { get; set; }
    public string ServiceName { get; set; } = null!;
    public string Endpoint { get; set; } = null!;
    public string Status { get; set; } = null!;
    public long? ResponseTimeMs { get; set; }
    public string? Details { get; set; }
    public DateTime LastCheckTime { get; set; }
    public int ConsecutiveFailures { get; set; }
}

/// <summary>
/// DTO para alerta
/// </summary>
public class AlertDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Severity { get; set; } = null!;
    public bool IsActive { get; set; }
    public string Status { get; set; } = null!;
    public DateTime? LastTriggeredAt { get; set; }
    public int TriggeredCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO para crear alerta
/// </summary>
public class CreateAlertDto
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Severity { get; set; } = null!;
    public string MetricName { get; set; } = null!;
    public string Operator { get; set; } = null!; // GreaterThan, LessThan, Equals, NotEquals
    public double Threshold { get; set; }
    public int EvaluationIntervalSeconds { get; set; } = 60;
    public int DatapointsToAlarm { get; set; } = 1;
    public bool EmailNotification { get; set; }
    public bool SlackNotification { get; set; }
    public bool TeamsNotification { get; set; }
    public string? WebhookUrl { get; set; }
}

/// <summary>
/// DTO para estadísticas de dashboard
/// </summary>
public class DashboardStatsDto
{
    public long TotalLogs { get; set; }
    public long TotalMetrics { get; set; }
    public int HealthyServices { get; set; }
    public int UnhealthyServices { get; set; }
    public int ActiveAlerts { get; set; }
    public int TriggeredAlerts { get; set; }
    public Dictionary<string, long> LogsByLevel { get; set; } = new();
    public List<MetricSummaryDto> TopMetrics { get; set; } = new();
}

/// <summary>
/// DTO para resumen de métrica
/// </summary>
public class MetricSummaryDto
{
    public string Name { get; set; } = null!;
    public double Value { get; set; }
    public DateTime LastUpdated { get; set; }
}

/// <summary>
/// DTO para paginación
/// </summary>
public class PaginatedDto<T>
{
    public List<T> Items { get; set; } = new();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (TotalCount + PageSize - 1) / PageSize;
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}
