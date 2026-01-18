namespace Observability.Platform.Domain.ValueObjects;

/// <summary>
/// Value Object para Log Level
/// </summary>
public class LogLevel : IEquatable<LogLevel>
{
    public string Value { get; private set; }

    public static readonly LogLevel Trace = new("Trace");
    public static readonly LogLevel Debug = new("Debug");
    public static readonly LogLevel Information = new("Information");
    public static readonly LogLevel Warning = new("Warning");
    public static readonly LogLevel Error = new("Error");
    public static readonly LogLevel Critical = new("Critical");
    public static readonly LogLevel None = new("None");

    private LogLevel(string value)
    {
        Value = value;
    }

    public static LogLevel FromString(string value)
    {
        return value.ToLower() switch
        {
            "trace" => Trace,
            "debug" => Debug,
            "information" => Information,
            "warning" => Warning,
            "error" => Error,
            "critical" => Critical,
            "none" => None,
            _ => throw new ArgumentException($"Invalid log level: {value}")
        };
    }

    public bool Equals(LogLevel? other) => other?.Value == Value;
    public override bool Equals(object? obj) => obj is LogLevel other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value;
}

/// <summary>
/// Value Object para Health Status
/// </summary>
public class HealthStatus : IEquatable<HealthStatus>
{
    public string Value { get; private set; }

    public static readonly HealthStatus Healthy = new("Healthy");
    public static readonly HealthStatus Degraded = new("Degraded");
    public static readonly HealthStatus Unhealthy = new("Unhealthy");

    private HealthStatus(string value)
    {
        Value = value;
    }

    public static HealthStatus FromString(string value)
    {
        return value.ToLower() switch
        {
            "healthy" => Healthy,
            "degraded" => Degraded,
            "unhealthy" => Unhealthy,
            _ => throw new ArgumentException($"Invalid health status: {value}")
        };
    }

    public bool Equals(HealthStatus? other) => other?.Value == Value;
    public override bool Equals(object? obj) => obj is HealthStatus other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value;
}
