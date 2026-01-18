using Observability.Platform.Domain.Aggregates;
using Observability.Platform.Domain.Repositories;

namespace Observability.Platform.Infrastructure.Data;

/// <summary>
/// Inicializador de base de datos con datos de demostración
/// </summary>
public static class DataInitializer
{
    public static async Task InitializeDatabaseAsync(IUnitOfWork unitOfWork)
    {
        // Crear health checks de demostración
        await CreateSampleHealthChecksAsync(unitOfWork);

        // Crear alertas de demostración
        await CreateSampleAlertsAsync(unitOfWork);
    }

    private static async Task CreateSampleHealthChecksAsync(IUnitOfWork unitOfWork)
    {
        // Verificar si ya existen
        var existing = await unitOfWork.HealthCheckRepository.GetByServiceNameAsync("API-Gateway");
        if (existing != null)
            return;

        var healthChecks = new List<HealthCheckAggregate>
        {
            HealthCheckAggregate.Create(
                Guid.NewGuid(),
                "API-Gateway",
                "http://localhost:5000/health"
            ),
            HealthCheckAggregate.Create(
                Guid.NewGuid(),
                "Database",
                "http://localhost:5000/health/db"
            ),
            HealthCheckAggregate.Create(
                Guid.NewGuid(),
                "Elasticsearch",
                "http://localhost:9200/_cluster/health"
            ),
            HealthCheckAggregate.Create(
                Guid.NewGuid(),
                "Redis",
                "http://localhost:6379"
            )
        };

        foreach (var hc in healthChecks)
        {
            await unitOfWork.HealthCheckRepository.AddAsync(hc);
        }

        await unitOfWork.SaveChangesAsync();
    }

    private static async Task CreateSampleAlertsAsync(IUnitOfWork unitOfWork)
    {
        // Verificar si ya existen
        var existing = await unitOfWork.AlertRepository.GetByNameUniqueAsync("High CPU Usage");
        if (existing != null)
            return;

        var alerts = new List<AlertAggregate>
        {
            AlertAggregate.Create(
                Guid.NewGuid(),
                "High CPU Usage",
                "Triggered when CPU usage exceeds 80%",
                "Warning",
                AlertRule.Create("cpu_usage", "GreaterThan", 80.0, 60, 2),
                NotificationChannels.Create(true, true, false, false, null)
            ),
            AlertAggregate.Create(
                Guid.NewGuid(),
                "Memory Pressure",
                "Triggered when memory usage exceeds 90%",
                "Critical",
                AlertRule.Create("memory_usage", "GreaterThan", 90.0, 60, 1),
                NotificationChannels.Create(true, true, true, false, null)
            ),
            AlertAggregate.Create(
                Guid.NewGuid(),
                "API Response Time",
                "Triggered when API response time exceeds 1000ms",
                "Warning",
                AlertRule.Create("api_response_time", "GreaterThan", 1000.0, 60, 3),
                NotificationChannels.Create(false, true, true, false, null)
            ),
            AlertAggregate.Create(
                Guid.NewGuid(),
                "Database Connection Pool Exhausted",
                "Triggered when database connections are exhausted",
                "Critical",
                AlertRule.Create("db_connections_available", "LessThan", 5.0, 30, 1),
                NotificationChannels.Create(true, true, true, false, null)
            )
        };

        foreach (var alert in alerts)
        {
            await unitOfWork.AlertRepository.AddAsync(alert);
        }

        await unitOfWork.SaveChangesAsync();
    }
}
