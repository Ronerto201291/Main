using System.Diagnostics.CodeAnalysis;

namespace Observability.Platform.Domain.ValueObjects;

/// <summary>
/// Value Object base
/// </summary>
public abstract class ValueObject : IEquatable<ValueObject>
{
    protected abstract IEnumerable<object?> GetEqualityComponents();

    public override bool Equals(object? obj)
    {
        if (obj is null || obj.GetType() != GetType())
            return false;

        var valueObject = (ValueObject)obj;
        return GetEqualityComponents().SequenceEqual(valueObject.GetEqualityComponents());
    }

    public bool Equals(ValueObject? other)
    {
        return Equals((object?)other);
    }

    public override int GetHashCode()
    {
        return GetEqualityComponents()
            .Select(x => x?.GetHashCode() ?? 0)
            .Aggregate((x, y) => new { x, y }.GetHashCode())
            .GetHashCode();
    }
}

/// <summary>
/// LogLevel Value Object
/// </summary>
public class LogLevel : ValueObject
{
    public static readonly LogLevel Debug = new("Debug");
    public static readonly LogLevel Information = new("Information");
    public static readonly LogLevel Warning = new("Warning");
    public static readonly LogLevel Error = new("Error");
    public static readonly LogLevel Critical = new("Critical");

    public string Value { get; }

    private LogLevel(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Log level cannot be empty", nameof(value));
        Value = value;
    }

    public static LogLevel Create(string value) => value?.Trim().ToLowerInvariant() switch
    {
        "debug" => Debug,
        "information" or "info" => Information,
        "warning" or "warn" => Warning,
        "error" => Error,
        "critical" or "fatal" => Critical,
        _ => throw new ArgumentException($"Invalid log level: {value}", nameof(value))
    };

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}

/// <summary>
/// MetricType Value Object
/// </summary>
public class MetricType : ValueObject
{
    public static readonly MetricType Gauge = new("Gauge");
    public static readonly MetricType Counter = new("Counter");
    public static readonly MetricType Histogram = new("Histogram");
    public static readonly MetricType Summary = new("Summary");

    public string Value { get; }

    private MetricType(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Metric type cannot be empty", nameof(value));
        Value = value;
    }

    public static MetricType Create(string value) => value?.Trim().ToLowerInvariant() switch
    {
        "gauge" => Gauge,
        "counter" => Counter,
        "histogram" => Histogram,
        "summary" => Summary,
        _ => throw new ArgumentException($"Invalid metric type: {value}", nameof(value))
    };

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}

/// <summary>
/// HealthStatus Value Object
/// </summary>
public class HealthStatus : ValueObject
{
    public static readonly HealthStatus Healthy = new("Healthy");
    public static readonly HealthStatus Degraded = new("Degraded");
    public static readonly HealthStatus Unhealthy = new("Unhealthy");

    public string Value { get; }

    private HealthStatus(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Health status cannot be empty", nameof(value));
        Value = value;
    }

    public static HealthStatus Create(string value) => value?.Trim().ToLowerInvariant() switch
    {
        "healthy" => Healthy,
        "degraded" => Degraded,
        "unhealthy" => Unhealthy,
        _ => throw new ArgumentException($"Invalid health status: {value}", nameof(value))
    };

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}

/// <summary>
/// Tags Value Object - para etiquetas/labels
/// </summary>
public class Tags : ValueObject
{
    private readonly Dictionary<string, string> _tags;

    public IReadOnlyDictionary<string, string> Values => _tags.AsReadOnly();

    private Tags(Dictionary<string, string> tags)
    {
        _tags = tags ?? throw new ArgumentNullException(nameof(tags));
    }

    public static Tags Create(Dictionary<string, string>? tags)
    {
        return new Tags(tags ?? new Dictionary<string, string>());
    }

    public static Tags Empty => new(new Dictionary<string, string>());

    public Tags AddTag(string key, string value)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Tag key cannot be empty", nameof(key));
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Tag value cannot be empty", nameof(value));

        var newTags = new Dictionary<string, string>(_tags) { [key] = value };
        return new Tags(newTags);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        foreach (var tag in _tags.OrderBy(x => x.Key))
            yield return tag.Key;

        foreach (var tag in _tags.OrderBy(x => x.Key))
            yield return tag.Value;
    }
}

/// <summary>
/// AlertSeverity Value Object
/// </summary>
public class AlertSeverity : ValueObject
{
    public static readonly AlertSeverity Info = new("Info", 1);
    public static readonly AlertSeverity Warning = new("Warning", 2);
    public static readonly AlertSeverity Critical = new("Critical", 3);

    public string Value { get; }
    public int Level { get; }

    private AlertSeverity(string value, int level)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Alert severity cannot be empty", nameof(value));
        Value = value;
        Level = level;
    }

    public static AlertSeverity Create(string value) => value?.Trim().ToLowerInvariant() switch
    {
        "info" => Info,
        "warning" => Warning,
        "critical" => Critical,
        _ => throw new ArgumentException($"Invalid alert severity: {value}", nameof(value))
    };

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
        yield return Level;
    }

    public override string ToString() => Value;
}
