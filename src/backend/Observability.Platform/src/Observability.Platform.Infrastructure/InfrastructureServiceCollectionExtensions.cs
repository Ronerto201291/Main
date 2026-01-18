using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Observability.Platform.Application.CommandHandlers;
using Observability.Platform.Application.Mappings;
using Observability.Platform.Application.QueryHandlers;
using Observability.Platform.Domain.Repositories;
using Observability.Platform.Domain.Services;
using Observability.Platform.Infrastructure.BackgroundJobs;
using Observability.Platform.Infrastructure.Backup;
using Observability.Platform.Infrastructure.Caching;
using Observability.Platform.Infrastructure.Data;
using Observability.Platform.Infrastructure.Services;
using StackExchange.Redis;

namespace Observability.Platform.Infrastructure;

/// <summary>
/// Extensiones para registrar servicios de infraestructura
/// </summary>
public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<ObservabilityDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.MigrationsAssembly(typeof(ObservabilityDbContext).Assembly.FullName);
                sqlOptions.CommandTimeout(30);
                sqlOptions.EnableRetryOnFailure(3, TimeSpan.FromSeconds(5), null);
            }));

        // Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Repositories
        services.AddScoped<ILogRepository, Infrastructure.Repositories.LogRepository>();
        services.AddScoped<IMetricRepository, Infrastructure.Repositories.MetricRepository>();
        services.AddScoped<IHealthCheckRepository, Infrastructure.Repositories.HealthCheckRepository>();
        services.AddScoped<IAlertRepository, Infrastructure.Repositories.AlertRepository>();

        // Domain Services
        services.AddScoped<IAlertEvaluationService, AlertEvaluationService>();
        services.AddScoped<IHealthCheckService, HealthCheckService>();
        services.AddScoped<IIngestionService, IngestionService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<AdvancedAlertService>();

        // Background Jobs
        services.AddScoped<HealthCheckBackgroundJob>();
        services.AddScoped<AlertEvaluationBackgroundJob>();
        services.AddScoped<DataRetentionBackgroundJob>();

        // Data Retention
        services.AddScoped(provider => new DataRetentionService(
            provider.GetRequiredService<IUnitOfWork>(),
            provider.GetRequiredService<ILogger<DataRetentionService>>(),
            logsRetentionDays: int.Parse(configuration["DataRetention:LogsRetentionDays"] ?? "30"),
            metricsRetentionDays: int.Parse(configuration["DataRetention:MetricsRetentionDays"] ?? "90"),
            healthCheckRetentionDays: int.Parse(configuration["DataRetention:HealthCheckRetentionDays"] ?? "60")
        ));

        // Backup & Recovery
        services.AddScoped<BackupAndRecoveryService>();

        // Redis Cache
        var redisConnection = configuration["Redis:Connection"] ?? "localhost:6379";
        var redis = ConnectionMultiplexer.Connect(redisConnection);
        services.AddSingleton<IConnectionMultiplexer>(redis);
        services.AddScoped<ICacheService, RedisCacheService>();
        services.AddScoped<RedisMonitoringService>();

        // Elasticsearch
        var elasticsearchUri = configuration["Elasticsearch:Uri"] ?? "http://localhost:9200";
        services.AddSingleton(_ => new ElasticsearchService(elasticsearchUri));
        services.AddScoped<ElasticsearchAdvancedService>();

        // Http Client
        services.AddHttpClient();

        // AutoMapper
        services.AddAutoMapper(typeof(MappingProfile));

        // MediatR
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(IngestLogCommandHandler).Assembly);
            cfg.RegisterServicesFromAssembly(typeof(GetLogByIdQueryHandler).Assembly);
        });

        return services;
    }
}
