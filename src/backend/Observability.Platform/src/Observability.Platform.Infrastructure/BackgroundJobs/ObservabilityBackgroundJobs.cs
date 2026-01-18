using Hangfire;
using Observability.Platform.Domain.Services;

namespace Observability.Platform.Infrastructure.BackgroundJobs;

/// <summary>
/// Background job para ejecutar health checks periódicamente
/// </summary>
public class HealthCheckBackgroundJob
{
    private readonly IHealthCheckService _healthCheckService;
    private readonly ILogger<HealthCheckBackgroundJob> _logger;

    public HealthCheckBackgroundJob(IHealthCheckService healthCheckService, ILogger<HealthCheckBackgroundJob> logger)
    {
        _healthCheckService = healthCheckService;
        _logger = logger;
    }

    /// <summary>
    /// Job para ejecutar health checks cada 5 minutos
    /// </summary>
    [AutomaticRetry(Attempts = 3)]
    public async Task ExecuteHealthChecksAsync()
    {
        _logger.LogInformation("Starting scheduled health check execution");

        try
        {
            await _healthCheckService.AggregateHealthStatusAsync();
            _logger.LogInformation("Health check execution completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing health checks");
            throw;
        }
    }
}

/// <summary>
/// Background job para evaluar alertas
/// </summary>
public class AlertEvaluationBackgroundJob
{
    private readonly IAlertEvaluationService _alertEvaluationService;
    private readonly ILogger<AlertEvaluationBackgroundJob> _logger;

    public AlertEvaluationBackgroundJob(IAlertEvaluationService alertEvaluationService, ILogger<AlertEvaluationBackgroundJob> logger)
    {
        _alertEvaluationService = alertEvaluationService;
        _logger = logger;
    }

    /// <summary>
    /// Job para evaluar alertas cada minuto
    /// </summary>
    [AutomaticRetry(Attempts = 2)]
    public async Task EvaluateAlertsAsync()
    {
        _logger.LogInformation("Starting scheduled alert evaluation");

        try
        {
            await _alertEvaluationService.EvaluateActiveAlertsAsync();
            _logger.LogInformation("Alert evaluation completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error evaluating alerts");
            throw;
        }
    }
}

/// <summary>
/// Background job para limpiar datos antiguos
/// </summary>
public class DataRetentionBackgroundJob
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DataRetentionBackgroundJob> _logger;
    private readonly int _retentionDays;

    public DataRetentionBackgroundJob(IUnitOfWork unitOfWork, ILogger<DataRetentionBackgroundJob> logger, int retentionDays = 30)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _retentionDays = retentionDays;
    }

    /// <summary>
    /// Job para limpiar logs antiguos (se ejecuta diariamente)
    /// </summary>
    [AutomaticRetry(Attempts = 1)]
    public async Task CleanupOldLogsAsync()
    {
        _logger.LogInformation("Starting cleanup of logs older than {Days} days", _retentionDays);

        try
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-_retentionDays);
            
            // En una implementación real, eliminaríamos logs de la BD
            // y también de Elasticsearch
            
            _logger.LogInformation("Cleanup completed");
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cleaning up old logs");
            throw;
        }
    }

    /// <summary>
    /// Job para agregar métricas (se ejecuta cada 5 minutos)
    /// </summary>
    [AutomaticRetry(Attempts = 2)]
    public async Task AggregateMetricsAsync()
    {
        _logger.LogInformation("Starting metric aggregation");

        try
        {
            // Obtener métricas de los últimos 5 minutos
            var endDate = DateTime.UtcNow;
            var startDate = endDate.AddMinutes(-5);

            var metrics = await _unitOfWork.MetricRepository.GetByDateRangeAsync(startDate, endDate);

            // Realizar agregaciones (promedio, suma, máximo, mínimo)
            var aggregatedMetrics = metrics
                .GroupBy(m => m.Name)
                .Select(g => new
                {
                    Name = g.Key,
                    Count = g.Count(),
                    Average = g.Average(m => m.Value),
                    Min = g.Min(m => m.Value),
                    Max = g.Max(m => m.Value),
                    Sum = g.Sum(m => m.Value)
                })
                .ToList();

            _logger.LogInformation("Aggregated {Count} metric groups", aggregatedMetrics.Count);
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error aggregating metrics");
            throw;
        }
    }
}

/// <summary>
/// Extensión para registrar background jobs
/// </summary>
public static class BackgroundJobExtensions
{
    public static IApplicationBuilder UseBackgroundJobs(this IApplicationBuilder app, IConfiguration configuration)
    {
        var recurringJobManager = app.ApplicationServices.GetRequiredService<IRecurringJobManager>();

        // Ejecutar health checks cada 5 minutos
        recurringJobManager.AddOrUpdate<HealthCheckBackgroundJob>(
            "execute-health-checks",
            job => job.ExecuteHealthChecksAsync(),
            "*/5 * * * *", // Cada 5 minutos
            new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc }
        );

        // Evaluar alertas cada minuto
        recurringJobManager.AddOrUpdate<AlertEvaluationBackgroundJob>(
            "evaluate-alerts",
            job => job.EvaluateAlertsAsync(),
            "* * * * *", // Cada minuto
            new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc }
        );

        // Limpiar logs antiguos diariamente a las 2:00 AM
        recurringJobManager.AddOrUpdate<DataRetentionBackgroundJob>(
            "cleanup-old-logs",
            job => job.CleanupOldLogsAsync(),
            "0 2 * * *", // Cada día a las 2:00 AM
            new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc }
        );

        // Agregar métricas cada 5 minutos
        recurringJobManager.AddOrUpdate<DataRetentionBackgroundJob>(
            "aggregate-metrics",
            job => job.AggregateMetricsAsync(),
            "*/5 * * * *", // Cada 5 minutos
            new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc }
        );

        return app;
    }
}
