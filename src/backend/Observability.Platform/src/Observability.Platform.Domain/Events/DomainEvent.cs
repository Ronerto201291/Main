using MediatR;

namespace Observability.Platform.Domain.Events;

/// <summary>
/// Base domain event para todos los eventos del dominio
/// </summary>
public abstract class DomainEvent : INotification
{
    public Guid AggregateId { get; set; }
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
    public Guid EventId { get; set; } = Guid.NewGuid();
}

/// <summary>
/// Evento de ingesta de logs
/// </summary>
public class LogIngestedEvent : DomainEvent
{
    public required string Level { get; set; }
    public required string Message { get; set; }
    public required string Source { get; set; }
    public Dictionary<string, object>? Properties { get; set; }
    public string? Exception { get; set; }
}

/// <summary>
/// Evento de métrica ingresa
/// </summary>
public class MetricReceivedEvent : DomainEvent
{
    public required string Name { get; set; }
    public required double Value { get; set; }
    public required string Unit { get; set; }
    public Dictionary<string, string>? Tags { get; set; }
    public required string Source { get; set; }
}

/// <summary>
/// Evento de métrica ingresa
/// </summary>
public class MetricReceivedEvent : DomainEvent
{
    public required string Name { get; set; }
    public required string Type { get; set; }
    public required double Value { get; set; }
    public required string Unit { get; set; }
    public required string Source { get; set; }
    public Dictionary<string, string>? Tags { get; set; }
    public DateTime Timestamp { get; set; }
}

/// <summary>
/// Evento de health check realizado
/// </summary>
public class HealthCheckCompletedEvent : DomainEvent
{
    public required string ServiceName { get; set; }
    public required string Status { get; set; }
    public string? Message { get; set; }
    public Dictionary<string, object>? Details { get; set; }
    public int DurationMs { get; set; }
}

/// <summary>
/// Evento de health check creado
/// </summary>
public class HealthCheckCreatedEvent : DomainEvent
{
    public required string ServiceName { get; set; }
    public required string Endpoint { get; set; }
    public required string Status { get; set; }
}

/// <summary>
/// Evento de health check fallido
/// </summary>
public class HealthCheckFailedEvent : DomainEvent
{
    public required string ServiceName { get; set; }
    public required string Status { get; set; }
    public string? Details { get; set; }
    public long? ResponseTimeMs { get; set; }
}

/// <summary>
/// Evento de alerta creada
/// </summary>
public class AlertCreatedEvent : DomainEvent
{
    public required string Name { get; set; }
    public required string Severity { get; set; }
    public required string Description { get; set; }
}

/// <summary>
/// Evento de alerta disparada
/// </summary>
public class AlertTriggeredEvent : DomainEvent
{
    public required string AlertName { get; set; }
    public required string Severity { get; set; }
    public required string Reason { get; set; }
    public int TriggeredCount { get; set; }
}

/// <summary>
/// Evento de alerta reconocida
/// </summary>
public class AlertAcknowledgedEvent : DomainEvent
{
    public required string AlertName { get; set; }
    public required string AcknowledgedBy { get; set; }
}

/// <summary>
/// Evento de alerta resuelta
/// </summary>
public class AlertResolvedEvent : DomainEvent
{
    public required string AlertName { get; set; }
}
