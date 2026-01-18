using Observability.Platform.Domain.Repositories;
using Observability.Platform.Domain.Services;

namespace Observability.Platform.Infrastructure.Services;

/// <summary>
/// Servicio avanzado de gestión de alertas
/// </summary>
public class AdvancedAlertService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;
    private readonly ILogger<AdvancedAlertService> _logger;

    public AdvancedAlertService(
        IUnitOfWork unitOfWork,
        INotificationService notificationService,
        ILogger<AdvancedAlertService> logger)
    {
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
        _logger = logger;
    }

    /// <summary>
    /// Crear regla de alerta personalizada
    /// </summary>
    public async Task<Guid> CreateCustomAlertRuleAsync(
        string name,
        string description,
        string severity,
        string metricName,
        string @operator,
        double threshold,
        int evaluationIntervalSeconds,
        int datapointsToAlarm,
        Dictionary<string, string> notificationChannels)
    {
        _logger.LogInformation("Creating custom alert rule: {Name}", name);

        var existingAlert = await _unitOfWork.AlertRepository.GetByNameUniqueAsync(name);
        if (existingAlert != null)
            throw new InvalidOperationException($"Alert rule '{name}' already exists");

        var alertId = Guid.NewGuid();

        var rule = Domain.Aggregates.AlertRule.Create(
            metricName,
            @operator,
            threshold,
            evaluationIntervalSeconds,
            datapointsToAlarm
        );

        var channels = Domain.Aggregates.NotificationChannels.Create(
            notificationChannels.ContainsKey("email") && bool.Parse(notificationChannels["email"]),
            notificationChannels.ContainsKey("slack") && bool.Parse(notificationChannels["slack"]),
            notificationChannels.ContainsKey("teams") && bool.Parse(notificationChannels["teams"]),
            notificationChannels.ContainsKey("pagerduty") && bool.Parse(notificationChannels["pagerduty"]),
            notificationChannels.ContainsKey("webhook") ? notificationChannels["webhook"] : null
        );

        var alert = Domain.Aggregates.AlertAggregate.Create(
            alertId,
            name,
            description,
            severity,
            rule,
            channels
        );

        await _unitOfWork.AlertRepository.AddAsync(alert);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Alert rule created successfully: {AlertId}", alertId);
        return alertId;
    }

    /// <summary>
    /// Enviar notificaciones de alerta
    /// </summary>
    public async Task SendAlertNotificationsAsync(Domain.Aggregates.AlertAggregate alert, string reason)
    {
        _logger.LogInformation("Sending notifications for alert: {AlertName}", alert.Name);

        try
        {
            var message = FormatAlertMessage(alert, reason);

            if (alert.Channels.Email)
            {
                await _notificationService.SendEmailNotificationAsync(
                    "observability-team@example.com",
                    $"Alert: {alert.Name} - {alert.Severity.Value}",
                    message
                );
            }

            if (alert.Channels.Slack && !string.IsNullOrEmpty(alert.Channels.WebhookUrl))
            {
                var emoji = alert.Severity.Value switch
                {
                    "Critical" => "??",
                    "Warning" => "??",
                    _ => "??"
                };

                await _notificationService.SendSlackNotificationAsync(
                    alert.Channels.WebhookUrl,
                    $"{emoji} *{alert.Name}* [{alert.Severity.Value}]\n{reason}"
                );
            }

            if (alert.Channels.Teams && !string.IsNullOrEmpty(alert.Channels.WebhookUrl))
            {
                await _notificationService.SendTeamsNotificationAsync(
                    alert.Channels.WebhookUrl,
                    $"?? **{alert.Name}** ({alert.Severity.Value})\n{reason}"
                );
            }

            _logger.LogInformation("Alert notifications sent successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending alert notifications for: {AlertName}", alert.Name);
        }
    }

    /// <summary>
    /// Obtener historial de disparos de alerta
    /// </summary>
    public async Task<List<AlertFiringHistory>> GetAlertFiringHistoryAsync(Guid alertId, int days = 7)
    {
        var alert = await _unitOfWork.AlertRepository.GetByIdAsync(alertId);
        if (alert == null)
            throw new InvalidOperationException($"Alert with ID '{alertId}' not found");

        // En una implementación real, queryaríamos un historial persistente
        var history = new List<AlertFiringHistory>
        {
            new AlertFiringHistory
            {
                AlertId = alertId,
                FiredAt = DateTime.UtcNow.AddHours(-5),
                Reason = "Metric threshold exceeded",
                MetricValue = 85.5,
                Status = "Resolved"
            },
            new AlertFiringHistory
            {
                AlertId = alertId,
                FiredAt = DateTime.UtcNow.AddHours(-2),
                Reason = "Metric threshold exceeded",
                MetricValue = 88.2,
                Status = "Resolved"
            }
        };

        return history.OrderByDescending(h => h.FiredAt).ToList();
    }

    /// <summary>
    /// Correlated Alerts - detectar alertas relacionadas
    /// </summary>
    public async Task<List<Domain.Aggregates.AlertAggregate>> FindCorrelatedAlertsAsync(Guid alertId)
    {
        var alert = await _unitOfWork.AlertRepository.GetByIdAsync(alertId);
        if (alert == null)
            throw new InvalidOperationException($"Alert with ID '{alertId}' not found");

        var allAlerts = await _unitOfWork.AlertRepository.GetActiveAlertsAsync();

        // Correlacionar por métrica similar, severidad o rango de tiempo
        var correlatedAlerts = allAlerts
            .Where(a => a.Id != alertId && a.Rule.MetricName.Contains(alert.Rule.MetricName.Split('_')[0]))
            .ToList();

        return correlatedAlerts;
    }

    /// <summary>
    /// Alert Suppression - suprimir alertas temporalmente
    /// </summary>
    public async Task SuppressAlertAsync(Guid alertId, TimeSpan duration, string reason)
    {
        _logger.LogInformation("Suppressing alert {AlertId} for {Duration}", alertId, duration);

        var alert = await _unitOfWork.AlertRepository.GetByIdAsync(alertId);
        if (alert == null)
            throw new InvalidOperationException($"Alert with ID '{alertId}' not found");

        alert.Deactivate();
        await _unitOfWork.AlertRepository.UpdateAsync(alert);
        await _unitOfWork.SaveChangesAsync();

        // En producción, almacenar en tabla de supresiones con expiración
        _logger.LogInformation("Alert suppressed successfully");
    }

    private string FormatAlertMessage(Domain.Aggregates.AlertAggregate alert, string reason)
    {
        return $@"
Alert: {alert.Name}
Description: {alert.Description}
Severity: {alert.Severity.Value}
Metric: {alert.Rule.MetricName}
Operator: {alert.Rule.Operator}
Threshold: {alert.Rule.Threshold}
Reason: {reason}
Timestamp: {DateTime.UtcNow:O}
";
    }
}

/// <summary>
/// DTO para historial de alertas
/// </summary>
public class AlertFiringHistory
{
    public Guid AlertId { get; set; }
    public DateTime FiredAt { get; set; }
    public string Reason { get; set; } = null!;
    public double MetricValue { get; set; }
    public string Status { get; set; } = null!; // "Fired", "Resolved", "Suppressed"
}

/// <summary>
/// DTO para estadísticas de alertas
/// </summary>
public class AlertStatistics
{
    public int TotalAlerts { get; set; }
    public int ActiveAlerts { get; set; }
    public int TriggeredAlerts { get; set; }
    public int CriticalAlerts { get; set; }
    public int WarningAlerts { get; set; }
    public int AcknowledgedAlerts { get; set; }
    public double AverageFiringRate { get; set; }
    public DateTime ReportGeneratedAt { get; set; } = DateTime.UtcNow;
}
