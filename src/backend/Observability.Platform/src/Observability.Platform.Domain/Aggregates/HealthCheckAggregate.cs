using Observability.Platform.Domain.Entities;
using Observability.Platform.Domain.ValueObjects;
using Observability.Platform.Domain.Events;

namespace Observability.Platform.Domain.Aggregates;

/// <summary>
/// Agregado de Health Check - raíz del agregado
/// </summary>
public class HealthCheckAggregate : Entity<Guid>
{
    public string ServiceName { get; private set; } = null!;
    public string Endpoint { get; private set; } = null!;
    public HealthStatus Status { get; private set; } = null!;
    public string? Details { get; private set; }
    public Dictionary<string, object>? Metadata { get; private set; }
    public long? ResponseTimeMs { get; private set; }
    public DateTime LastCheckTime { get; private set; }
    public int ConsecutiveFailures { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private HealthCheckAggregate() { }

    public static HealthCheckAggregate Create(
        Guid id,
        string serviceName,
        string endpoint,
        string initialStatus = "Healthy")
    {
        var aggregate = new HealthCheckAggregate
        {
            Id = id,
            ServiceName = serviceName ?? throw new ArgumentNullException(nameof(serviceName)),
            Endpoint = endpoint ?? throw new ArgumentNullException(nameof(endpoint)),
            Status = HealthStatus.Create(initialStatus),
            ConsecutiveFailures = 0,
            LastCheckTime = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        aggregate.RaiseDomainEvent(new Events.HealthCheckCreatedEvent
        {
            AggregateId = id,
            ServiceName = serviceName,
            Endpoint = endpoint,
            Status = initialStatus
        });

        return aggregate;
    }

    public void ReportHealthCheck(string status, long responseTimeMs, string? details = null, Dictionary<string, object>? metadata = null)
    {
        Status = HealthStatus.Create(status);
        ResponseTimeMs = responseTimeMs;
        Details = details;
        Metadata = metadata;
        LastCheckTime = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;

        // Actualizar contador de fallos consecutivos
        if (Status == HealthStatus.Healthy)
        {
            ConsecutiveFailures = 0;
        }
        else
        {
            ConsecutiveFailures++;
        }

        // Generar evento de cambio de estado
        if (Status != HealthStatus.Healthy && ConsecutiveFailures == 1)
        {
            RaiseDomainEvent(new Events.HealthCheckFailedEvent
            {
                AggregateId = Id,
                ServiceName = ServiceName,
                Status = status,
                Details = details,
                ResponseTimeMs = responseTimeMs
            });
        }
    }

    public bool IsUnhealthy => Status == HealthStatus.Unhealthy || ConsecutiveFailures >= 3;
}
