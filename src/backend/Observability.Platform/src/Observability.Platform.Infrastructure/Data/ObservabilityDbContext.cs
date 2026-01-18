using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Observability.Platform.Domain.Aggregates;
using Observability.Platform.Domain.ValueObjects;

namespace Observability.Platform.Infrastructure.Data;

/// <summary>
/// DbContext para Observability Platform
/// </summary>
public class ObservabilityDbContext : DbContext
{
    public DbSet<LogAggregate> Logs { get; set; } = null!;
    public DbSet<MetricAggregate> Metrics { get; set; } = null!;
    public DbSet<HealthCheckAggregate> HealthChecks { get; set; } = null!;
    public DbSet<AlertAggregate> Alerts { get; set; } = null!;

    public ObservabilityDbContext(DbContextOptions<ObservabilityDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurar agregados
        ConfigureLogAggregate(modelBuilder);
        ConfigureMetricAggregate(modelBuilder);
        ConfigureHealthCheckAggregate(modelBuilder);
        ConfigureAlertAggregate(modelBuilder);

        // Configuración global
        modelBuilder.HasDefaultSchema("observability");
    }

    private void ConfigureLogAggregate(ModelBuilder modelBuilder)
    {
        var builder = modelBuilder.Entity<LogAggregate>();

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Source)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(l => l.Message)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(l => l.Exception)
            .HasMaxLength(8000);

        builder.Property(l => l.Level)
            .HasConversion(
                v => v.Value,
                v => LogLevel.Create(v)
            )
            .HasMaxLength(50);

        builder.Property(l => l.Tags)
            .HasConversion(
                v => System.Text.Json.JsonSerializer.Serialize(v.Values),
                v => Tags.Create(System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(v))
            )
            .HasColumnName("Tags");

        builder.Property(l => l.ContextData)
            .HasConversion(
                v => System.Text.Json.JsonSerializer.Serialize(v),
                v => System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(v)
            );

        builder.Property(l => l.CreatedAt)
            .IsRequired();

        builder.Property(l => l.Timestamp)
            .IsRequired();

        builder.HasIndex(l => l.Source);
        builder.HasIndex(l => l.Level);
        builder.HasIndex(l => l.Timestamp);
        builder.HasIndex(l => new { l.Source, l.Timestamp });
    }

    private void ConfigureMetricAggregate(ModelBuilder modelBuilder)
    {
        var builder = modelBuilder.Entity<MetricAggregate>();

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Name)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(m => m.Source)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(m => m.Unit)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(m => m.Type)
            .HasConversion(
                v => v.Value,
                v => MetricType.Create(v)
            )
            .HasMaxLength(50);

        builder.Property(m => m.Tags)
            .HasConversion(
                v => System.Text.Json.JsonSerializer.Serialize(v.Values),
                v => Tags.Create(System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(v))
            )
            .HasColumnName("Tags");

        builder.Property(m => m.Metadata)
            .HasConversion(
                v => System.Text.Json.JsonSerializer.Serialize(v),
                v => System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(v)
            );

        builder.Property(m => m.CreatedAt)
            .IsRequired();

        builder.Property(m => m.Timestamp)
            .IsRequired();

        builder.HasIndex(m => m.Name);
        builder.HasIndex(m => m.Source);
        builder.HasIndex(m => m.Timestamp);
        builder.HasIndex(m => new { m.Name, m.Timestamp });
    }

    private void ConfigureHealthCheckAggregate(ModelBuilder modelBuilder)
    {
        var builder = modelBuilder.Entity<HealthCheckAggregate>();

        builder.HasKey(h => h.Id);

        builder.Property(h => h.ServiceName)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(h => h.Endpoint)
            .IsRequired()
            .HasMaxLength(512);

        builder.Property(h => h.Status)
            .HasConversion(
                v => v.Value,
                v => HealthStatus.Create(v)
            )
            .HasMaxLength(50);

        builder.Property(h => h.Details)
            .HasMaxLength(2000);

        builder.Property(h => h.Metadata)
            .HasConversion(
                v => System.Text.Json.JsonSerializer.Serialize(v),
                v => System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(v)
            );

        builder.Property(h => h.CreatedAt)
            .IsRequired();

        builder.Property(h => h.UpdatedAt)
            .IsRequired();

        builder.HasIndex(h => h.ServiceName).IsUnique();
        builder.HasIndex(h => h.Status);
        builder.HasIndex(h => h.UpdatedAt);
    }

    private void ConfigureAlertAggregate(ModelBuilder modelBuilder)
    {
        var builder = modelBuilder.Entity<AlertAggregate>();

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(a => a.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(a => a.Severity)
            .HasConversion(
                v => v.Value,
                v => AlertSeverity.Create(v)
            )
            .HasMaxLength(50);

        builder.Property(a => a.Status)
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<AlertStatus>(v)
            )
            .HasMaxLength(50);

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        builder.Property(a => a.UpdatedAt)
            .IsRequired();

        builder.HasIndex(a => a.Name).IsUnique();
        builder.HasIndex(a => a.IsActive);
        builder.HasIndex(a => a.Status);
        builder.HasIndex(a => a.Severity);
    }
}
