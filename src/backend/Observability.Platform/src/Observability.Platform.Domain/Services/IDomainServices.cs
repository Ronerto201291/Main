namespace Observability.Platform.Domain.Services;

/// <summary>
/// Servicio de dominio para evaluación de alertas
/// </summary>
public interface IAlertEvaluationService
{
    Task EvaluateActiveAlertsAsync(CancellationToken cancellationToken = default);
    bool ShouldTriggerAlert(double metricValue, string @operator, double threshold);
}

/// <summary>
/// Servicio de dominio para health checks
/// </summary>
public interface IHealthCheckService
{
    Task<(bool IsHealthy, long ResponseTimeMs, string Details)> PerformHealthCheckAsync(string endpoint);
    Task AggregateHealthStatusAsync();
}

/// <summary>
/// Servicio de dominio para ingestión de datos
/// </summary>
public interface IIngestionService
{
    Task ProcessLogsAsync(CancellationToken cancellationToken = default);
    Task ProcessMetricsAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Servicio de notificación
/// </summary>
public interface INotificationService
{
    Task SendEmailNotificationAsync(string email, string subject, string body);
    Task SendSlackNotificationAsync(string webhookUrl, string message);
    Task SendTeamsNotificationAsync(string webhookUrl, string message);
    Task SendWebhookNotificationAsync(string webhookUrl, string payload);
}

/// <summary>
/// Servicio de publicación de eventos
/// </summary>
public interface IEventPublisher
{
    Task PublishAsync<TEvent>(TEvent eventToPublish, CancellationToken cancellationToken = default) where TEvent : class;
}
