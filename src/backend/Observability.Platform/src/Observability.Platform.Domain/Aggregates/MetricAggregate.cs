using Observability.Platform.Domain.Entities;
using Observability.Platform.Domain.ValueObjects;
using Observability.Platform.Domain.Events;

namespace Observability.Platform.Domain.Aggregates;

/// <summary>
/// Agregado de Métrica - raíz del agregado
/// </summary>
public class MetricAggregate : Entity<Guid>
{
    public string Name { get; private set; } = null!;
    public MetricType Type { get; private set; } = null!;
    public double Value { get; private set; }
    public string Unit { get; private set; } = null!;
    public Tags Tags { get; private set; } = null!;
    public Dictionary<string, object>? Metadata { get; private set; }
    public DateTime Timestamp { get; private set; }
    public string Source { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    private MetricAggregate() { }

    public static MetricAggregate Create(
        Guid id,
        string name,
        string metricType,
        double value,
        string unit,
        string source,
        Dictionary<string, string>? tags = null,
        Dictionary<string, object>? metadata = null,
        DateTime? timestamp = null)
    {
        var aggregate = new MetricAggregate
        {
            Id = id,
            Name = name ?? throw new ArgumentNullException(nameof(name)),
            Type = MetricType.Create(metricType),
            Value = value,
            Unit = unit ?? throw new ArgumentNullException(nameof(unit)),
            Source = source ?? throw new ArgumentNullException(nameof(source)),
            Tags = Tags.Create(tags),
            Metadata = metadata,
            Timestamp = timestamp ?? DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        aggregate.RaiseDomainEvent(new Events.MetricReceivedEvent
        {
            AggregateId = id,
            Name = name,
            Type = metricType,
            Value = value,
            Unit = unit,
            Source = source,
            Tags = tags,
            Timestamp = timestamp ?? DateTime.UtcNow
        });

        return aggregate;
    }

    public void UpdateValue(double newValue)
    {
        if (newValue < 0 && Type == MetricType.Counter)
            throw new InvalidOperationException("Counter metrics cannot have negative values");

        Value = newValue;
    }

    public void AddTag(string key, string value)
    {
        Tags = Tags.AddTag(key, value);
    }
}
