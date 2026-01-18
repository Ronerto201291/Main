using Observability.Platform.Domain.Entities;
using Observability.Platform.Domain.ValueObjects;
using Observability.Platform.Domain.Events;

namespace Observability.Platform.Domain.Aggregates;

/// <summary>
/// Agregado de Log - raíz del agregado
/// </summary>
public class LogAggregate : Entity<Guid>
{
    public string Source { get; private set; } = null!;
    public LogLevel Level { get; private set; } = null!;
    public string Message { get; private set; } = null!;
    public string? Exception { get; private set; }
    public Tags Tags { get; private set; } = null!;
    public Dictionary<string, object>? ContextData { get; private set; }
    public DateTime Timestamp { get; private set; }
    public int? TraceId { get; private set; }
    public int? SpanId { get; private set; }
    public bool IsProcessed { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private LogAggregate() { }

    public static LogAggregate Create(
        Guid id,
        string source,
        string level,
        string message,
        string? exception = null,
        Dictionary<string, string>? tags = null,
        Dictionary<string, object>? contextData = null,
        DateTime? timestamp = null,
        int? traceId = null,
        int? spanId = null)
    {
        var aggregate = new LogAggregate
        {
            Id = id,
            Source = source ?? throw new ArgumentNullException(nameof(source)),
            Level = LogLevel.Create(level),
            Message = message ?? throw new ArgumentNullException(nameof(message)),
            Exception = exception,
            Tags = Tags.Create(tags),
            ContextData = contextData,
            Timestamp = timestamp ?? DateTime.UtcNow,
            TraceId = traceId,
            SpanId = spanId,
            IsProcessed = false,
            CreatedAt = DateTime.UtcNow
        };

        aggregate.RaiseDomainEvent(new Events.LogIngestedEvent
        {
            AggregateId = id,
            Level = level,
            Message = message,
            Source = source,
            Properties = contextData,
            Exception = exception
        });

        return aggregate;
    }

    public void MarkAsProcessed()
    {
        IsProcessed = true;
    }

    public void AddTag(string key, string value)
    {
        Tags = Tags.AddTag(key, value);
    }
}
