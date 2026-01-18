using Observability.Platform.Domain.Repositories;
using Observability.Platform.Domain.Services;

namespace Observability.Platform.Infrastructure.Services;

/// <summary>
/// Implementación del servicio de evaluación de alertas
/// </summary>
public class AlertEvaluationService : IAlertEvaluationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AlertEvaluationService> _logger;
    private readonly INotificationService _notificationService;

    public AlertEvaluationService(IUnitOfWork unitOfWork, ILogger<AlertEvaluationService> logger, INotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _notificationService = notificationService;
    }

    public async Task EvaluateActiveAlertsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting alert evaluation");

        var activeAlerts = await _unitOfWork.AlertRepository.GetActiveAlertsAsync();

        foreach (var alert in activeAlerts)
        {
            try
            {
                // Obtener última métrica para la alerta
                var latestMetric = await _unitOfWork.MetricRepository.GetLatestByNameAsync(alert.Rule.MetricName);

                if (latestMetric != null)
                {
                    if (ShouldTriggerAlert(latestMetric.Value, alert.Rule.Operator, alert.Rule.Threshold))
                    {
                        _logger.LogWarning("Alert {AlertName} triggered with metric value {Value}", alert.Name, latestMetric.Value);
                        alert.Trigger($"Metric value {latestMetric.Value} triggered the alert rule");
                        await _unitOfWork.AlertRepository.UpdateAsync(alert);

                        // Enviar notificaciones
                        if (alert.Channels.Slack && !string.IsNullOrEmpty(alert.Channels.WebhookUrl))
                        {
                            await _notificationService.SendSlackNotificationAsync(
                                alert.Channels.WebhookUrl,
                                $"?? Alert '{alert.Name}' has been triggered!\nSeverity: {alert.Severity.Value}\nMetric: {alert.Rule.MetricName} = {latestMetric.Value}"
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error evaluating alert {AlertName}", alert.Name);
            }
        }

        await _unitOfWork.SaveChangesAsync();
        _logger.LogInformation("Alert evaluation completed");
    }

    public bool ShouldTriggerAlert(double metricValue, string @operator, double threshold)
    {
        return @operator switch
        {
            "GreaterThan" => metricValue > threshold,
            "LessThan" => metricValue < threshold,
            "Equals" => Math.Abs(metricValue - threshold) < 0.0001,
            "NotEquals" => Math.Abs(metricValue - threshold) >= 0.0001,
            _ => false
        };
    }
}

/// <summary>
/// Implementación del servicio de health checks
/// </summary>
public class HealthCheckService : IHealthCheckService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<HealthCheckService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    public HealthCheckService(IUnitOfWork unitOfWork, ILogger<HealthCheckService> logger, IHttpClientFactory httpClientFactory)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<(bool IsHealthy, long ResponseTimeMs, string Details)> PerformHealthCheckAsync(string endpoint)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        try
        {
            using var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(10);

            var response = await client.GetAsync(endpoint);
            stopwatch.Stop();

            var isHealthy = response.IsSuccessStatusCode;
            return (isHealthy, stopwatch.ElapsedMilliseconds, $"Status: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Health check failed for endpoint {Endpoint}", endpoint);
            return (false, stopwatch.ElapsedMilliseconds, $"Error: {ex.Message}");
        }
    }

    public async Task AggregateHealthStatusAsync()
    {
        _logger.LogInformation("Starting health check aggregation");

        var healthChecks = (await _unitOfWork.HealthCheckRepository.GetAllAsync()).ToList();

        foreach (var healthCheck in healthChecks)
        {
            var (isHealthy, responseTime, details) = await PerformHealthCheckAsync(healthCheck.Endpoint);
            
            var status = isHealthy ? "Healthy" : "Unhealthy";
            healthCheck.ReportHealthCheck(status, responseTime, details);

            await _unitOfWork.HealthCheckRepository.UpdateAsync(healthCheck);
        }

        await _unitOfWork.SaveChangesAsync();
        _logger.LogInformation("Health check aggregation completed");
    }
}

/// <summary>
/// Implementación del servicio de ingestión
/// </summary>
public class IngestionService : IIngestionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ElasticsearchService _elasticsearchService;
    private readonly ILogger<IngestionService> _logger;

    public IngestionService(IUnitOfWork unitOfWork, ElasticsearchService elasticsearchService, ILogger<IngestionService> logger)
    {
        _unitOfWork = unitOfWork;
        _elasticsearchService = elasticsearchService;
        _logger = logger;
    }

    public async Task ProcessLogsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting log processing");

        try
        {
            var unprocessedLogs = await _unitOfWork.LogRepository.GetUnprocessedAsync();

            foreach (var log in unprocessedLogs)
            {
                log.MarkAsProcessed();
                await _unitOfWork.LogRepository.UpdateAsync(log);
            }

            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Processed {Count} logs", unprocessedLogs.Count());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing logs");
        }
    }

    public async Task ProcessMetricsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting metric processing");

        try
        {
            // Obtener métricas de los últimos 5 minutos
            var startDate = DateTime.UtcNow.AddMinutes(-5);
            var endDate = DateTime.UtcNow;
            var metrics = await _unitOfWork.MetricRepository.GetByDateRangeAsync(startDate, endDate);

            // Calcular agregaciones si es necesario
            var metricsList = metrics.ToList();
            _logger.LogInformation("Processed {Count} metrics", metricsList.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing metrics");
        }
    }
}
