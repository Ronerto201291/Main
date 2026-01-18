using Observability.Platform.Domain.Entities;
using Observability.Platform.Domain.ValueObjects;
using Observability.Platform.Domain.Events;

namespace Observability.Platform.Domain.Aggregates;

/// <summary>
/// Agregado de Alerta - raíz del agregado
/// </summary>
public class AlertAggregate : Entity<Guid>
{
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public AlertSeverity Severity { get; private set; } = null!;
    public AlertRule Rule { get; private set; } = null!;
    public bool IsActive { get; private set; }
    public AlertStatus Status { get; private set; }
    public DateTime? LastTriggeredAt { get; private set; }
    public int TriggeredCount { get; private set; }
    public NotificationChannels Channels { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private AlertAggregate() { }

    public static AlertAggregate Create(
        Guid id,
        string name,
        string description,
        string severity,
        AlertRule rule,
        NotificationChannels? channels = null)
    {
        var aggregate = new AlertAggregate
        {
            Id = id,
            Name = name ?? throw new ArgumentNullException(nameof(name)),
            Description = description ?? throw new ArgumentNullException(nameof(description)),
            Severity = AlertSeverity.Create(severity),
            Rule = rule ?? throw new ArgumentNullException(nameof(rule)),
            IsActive = true,
            Status = AlertStatus.Healthy,
            TriggeredCount = 0,
            Channels = channels ?? NotificationChannels.Empty(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        aggregate.RaiseDomainEvent(new Events.AlertCreatedEvent
        {
            AggregateId = id,
            Name = name,
            Severity = severity,
            Description = description
        });

        return aggregate;
    }

    public void Trigger(string reason)
    {
        if (!IsActive)
            throw new InvalidOperationException("Cannot trigger an inactive alert");

        LastTriggeredAt = DateTime.UtcNow;
        TriggeredCount++;
        Status = AlertStatus.Triggered;

        RaiseDomainEvent(new Events.AlertTriggeredEvent
        {
            AggregateId = Id,
            AlertName = Name,
            Severity = Severity.Value,
            Reason = reason,
            TriggeredCount = TriggeredCount
        });
    }

    public void Acknowledge(string acknowledgedBy)
    {
        Status = AlertStatus.Acknowledged;
        UpdatedAt = DateTime.UtcNow;

        RaiseDomainEvent(new Events.AlertAcknowledgedEvent
        {
            AggregateId = Id,
            AlertName = Name,
            AcknowledgedBy = acknowledgedBy
        });
    }

    public void Resolve()
    {
        Status = AlertStatus.Resolved;
        UpdatedAt = DateTime.UtcNow;

        RaiseDomainEvent(new Events.AlertResolvedEvent
        {
            AggregateId = Id,
            AlertName = Name
        });
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reactivate()
    {
        IsActive = true;
        Status = AlertStatus.Healthy;
        UpdatedAt = DateTime.UtcNow;
    }
}

/// <summary>
/// Rule para evaluación de alertas
/// </summary>
public class AlertRule : ValueObject
{
    public string MetricName { get; }
    public string Operator { get; } // "GreaterThan", "LessThan", "Equals", "NotEquals"
    public double Threshold { get; }
    public int EvaluationIntervalSeconds { get; }
    public int DatapointsToAlarm { get; }

    private AlertRule(string metricName, string op, double threshold, int interval, int datapointsToAlarm)
    {
        MetricName = metricName ?? throw new ArgumentNullException(nameof(metricName));
        Operator = op ?? throw new ArgumentNullException(nameof(op));
        Threshold = threshold;
        EvaluationIntervalSeconds = interval;
        DatapointsToAlarm = datapointsToAlarm;
    }

    public static AlertRule Create(string metricName, string op, double threshold, int interval, int datapointsToAlarm)
    {
        if (!new[] { "GreaterThan", "LessThan", "Equals", "NotEquals" }.Contains(op))
            throw new ArgumentException($"Invalid operator: {op}", nameof(op));

        return new AlertRule(metricName, op, threshold, interval, datapointsToAlarm);
    }

    public bool Evaluate(double value) => Operator switch
    {
        "GreaterThan" => value > Threshold,
        "LessThan" => value < Threshold,
        "Equals" => Math.Abs(value - Threshold) < 0.0001,
        "NotEquals" => Math.Abs(value - Threshold) >= 0.0001,
        _ => throw new InvalidOperationException($"Unknown operator: {Operator}")
    };

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return MetricName;
        yield return Operator;
        yield return Threshold;
        yield return EvaluationIntervalSeconds;
        yield return DatapointsToAlarm;
    }
}

/// <summary>
/// Canales de notificación
/// </summary>
public class NotificationChannels : ValueObject
{
    public bool Email { get; }
    public bool Slack { get; }
    public bool Teams { get; }
    public bool PagerDuty { get; }
    public string? WebhookUrl { get; }

    private NotificationChannels(bool email, bool slack, bool teams, bool pagerDuty, string? webhookUrl)
    {
        Email = email;
        Slack = slack;
        Teams = teams;
        PagerDuty = pagerDuty;
        WebhookUrl = webhookUrl;
    }

    public static NotificationChannels Create(bool email, bool slack, bool teams, bool pagerDuty, string? webhookUrl = null)
    {
        return new NotificationChannels(email, slack, teams, pagerDuty, webhookUrl);
    }

    public static NotificationChannels Empty() => new(false, false, false, false, null);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Email;
        yield return Slack;
        yield return Teams;
        yield return PagerDuty;
        yield return WebhookUrl;
    }
}

/// <summary>
/// Estados de Alert
/// </summary>
public enum AlertStatus
{
    Healthy,
    Triggered,
    Acknowledged,
    Resolved
}
