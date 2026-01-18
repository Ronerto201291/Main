using Microsoft.EntityFrameworkCore;
using Observability.Platform.Domain.Aggregates;
using Observability.Platform.Domain.ValueObjects;

namespace Observability.Platform.Infrastructure.Data;

/// <summary>
/// Seeder de datos para inicialización de la base de datos
/// </summary>
public static class DataSeeder
{
    public static async Task SeedAsync(ObservabilityDbContext context)
    {
        // Solo ejecutar si está vacía
        if (context.Logs.Any() || context.Metrics.Any() || context.HealthChecks.Any() || context.Alerts.Any())
            return;

        // Seed Logs
        await SeedLogsAsync(context);

        // Seed Metrics
        await SeedMetricsAsync(context);

        // Seed Health Checks
        await SeedHealthChecksAsync(context);

        // Seed Alerts
        await SeedAlertsAsync(context);

        await context.SaveChangesAsync();
    }

    private static async Task SeedLogsAsync(ObservabilityDbContext context)
    {
        var logs = new List<LogAggregate>();

        for (int i = 0; i < 100; i++)
        {
            var timestamp = DateTime.UtcNow.AddMinutes(-i * 5);
            var level = i % 10 switch
            {
                0 => "Error",
                1 => "Critical",
                2 => "Warning",
                _ => "Information"
            };

            var source = i % 3 switch
            {
                0 => "API-Gateway",
                1 => "Database-Service",
                _ => "Cache-Service"
            };

            var log = LogAggregate.Create(
                Guid.NewGuid(),
                source,
                level,
                $"Sample log message #{i}",
                i % 5 == 0 ? "Sample exception stack trace" : null,
                new Dictionary<string, string>
                {
                    { "environment", "production" },
                    { "region", "us-east-1" },
                    { "version", "1.0.0" }
                },
                new Dictionary<string, object>
                {
                    { "userId", Guid.NewGuid() },
                    { "requestId", $"req-{i}" }
                },
                timestamp
            );

            logs.Add(log);
        }

        await context.Logs.AddRangeAsync(logs);
    }

    private static async Task SeedMetricsAsync(ObservabilityDbContext context)
    {
        var metrics = new List<MetricAggregate>();
        var metricNames = new[] { "cpu_usage", "memory_usage", "disk_io", "network_latency", "request_duration" };

        for (int i = 0; i < 50; i++)
        {
            var metricName = metricNames[i % metricNames.Length];
            var timestamp = DateTime.UtcNow.AddMinutes(-i * 2);
            var value = Random.Shared.NextDouble() * 100;

            var metric = MetricAggregate.Create(
                Guid.NewGuid(),
                metricName,
                "Gauge",
                value,
                metricName switch
                {
                    "cpu_usage" => "%",
                    "memory_usage" => "MB",
                    "disk_io" => "Mbps",
                    "network_latency" => "ms",
                    "request_duration" => "ms",
                    _ => "unit"
                },
                i % 2 == 0 ? "server-1" : "server-2",
                new Dictionary<string, string>
                {
                    { "environment", "production" },
                    { "zone", i % 2 == 0 ? "zone-a" : "zone-b" }
                },
                null,
                timestamp
            );

            metrics.Add(metric);
        }

        await context.Metrics.AddRangeAsync(metrics);
    }

    private static async Task SeedHealthChecksAsync(ObservabilityDbContext context)
    {
        var services = new[] 
        { 
            ("API-Gateway", "http://localhost:5000/health"),
            ("Database", "http://localhost:1433/health"),
            ("Cache", "http://localhost:6379/health"),
            ("Elasticsearch", "http://localhost:9200/_cluster/health"),
            ("Auth-Service", "http://localhost:5001/health")
        };

        var healthChecks = services.Select(s =>
            HealthCheckAggregate.Create(Guid.NewGuid(), s.Item1, s.Item2)
        ).ToList();

        // Simular algunos checks ejecutados
        foreach (var hc in healthChecks.Take(3))
        {
            hc.ReportHealthCheck("Healthy", Random.Shared.Next(50, 200), "Service is healthy");
        }

        foreach (var hc in healthChecks.Skip(3))
        {
            hc.ReportHealthCheck("Degraded", Random.Shared.Next(500, 1000), "Slow response time");
        }

        await context.HealthChecks.AddRangeAsync(healthChecks);
    }

    private static async Task SeedAlertsAsync(ObservabilityDbContext context)
    {
        var alertConfigs = new[]
        {
            ("High CPU Usage", "Alert when CPU exceeds 80%", "Warning", "cpu_usage", "GreaterThan", 80.0),
            ("High Memory Usage", "Alert when memory exceeds 85%", "Critical", "memory_usage", "GreaterThan", 85.0),
            ("High Latency", "Alert when latency exceeds 500ms", "Warning", "network_latency", "GreaterThan", 500.0),
            ("Slow Requests", "Alert when request duration exceeds 2000ms", "Warning", "request_duration", "GreaterThan", 2000.0),
            ("Low Disk Space", "Alert when disk usage exceeds 90%", "Critical", "disk_io", "GreaterThan", 90.0)
        };

        var alerts = new List<AlertAggregate>();

        foreach (var config in alertConfigs)
        {
            var rule = AlertRule.Create(config.Item4, config.Item5, config.Item6, 60, 2);
            var channels = NotificationChannels.Create(true, true, true, false, null);

            var alert = AlertAggregate.Create(
                Guid.NewGuid(),
                config.Item1,
                config.Item2,
                config.Item3,
                rule,
                channels
            );

            alerts.Add(alert);
        }

        await context.Alerts.AddRangeAsync(alerts);
    }
}
