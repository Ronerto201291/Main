using Xunit;
using Observability.Platform.Domain.Aggregates;

namespace Observability.Platform.Tests.Domain;

public class AggregateTests
{
    [Fact]
    public void LogAggregate_Create_WithValidData_CreatesSuccessfully()
    {
        // Arrange
        var id = Guid.NewGuid();
        var source = "TestApp";
        var level = "Information";
        var message = "Test message";

        // Act
        var log = LogAggregate.Create(id, source, level, message);

        // Assert
        Assert.NotNull(log);
        Assert.Equal(id, log.Id);
        Assert.Equal(source, log.Source);
        Assert.Equal(level, log.Level.Value);
        Assert.Equal(message, log.Message);
        Assert.Single(log.DomainEvents);
    }

    [Fact]
    public void LogAggregate_MarkAsProcessed_UpdatesProcessedFlag()
    {
        // Arrange
        var log = LogAggregate.Create(
            Guid.NewGuid(), "TestApp", "Information", "Test message"
        );
        Assert.False(log.IsProcessed);

        // Act
        log.MarkAsProcessed();

        // Assert
        Assert.True(log.IsProcessed);
    }

    [Fact]
    public void MetricAggregate_Create_WithValidData_CreatesSuccessfully()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "cpu_usage";
        var type = "Gauge";
        var value = 45.5;

        // Act
        var metric = MetricAggregate.Create(id, name, type, value, "%", "server1");

        // Assert
        Assert.NotNull(metric);
        Assert.Equal(id, metric.Id);
        Assert.Equal(name, metric.Name);
        Assert.Equal(type, metric.Type.Value);
        Assert.Equal(value, metric.Value);
    }

    [Fact]
    public void HealthCheckAggregate_Create_WithValidData_CreatesSuccessfully()
    {
        // Arrange
        var id = Guid.NewGuid();
        var serviceName = "API";
        var endpoint = "http://localhost:5000/health";

        // Act
        var healthCheck = HealthCheckAggregate.Create(id, serviceName, endpoint);

        // Assert
        Assert.NotNull(healthCheck);
        Assert.Equal(id, healthCheck.Id);
        Assert.Equal(serviceName, healthCheck.ServiceName);
        Assert.Equal(endpoint, healthCheck.Endpoint);
        Assert.Equal("Healthy", healthCheck.Status.Value);
    }

    [Fact]
    public void HealthCheckAggregate_ReportHealthCheck_UpdatesStatus()
    {
        // Arrange
        var healthCheck = HealthCheckAggregate.Create(
            Guid.NewGuid(), "API", "http://localhost:5000/health"
        );

        // Act
        healthCheck.ReportHealthCheck("Unhealthy", 5000, "Connection timeout");

        // Assert
        Assert.Equal("Unhealthy", healthCheck.Status.Value);
        Assert.Equal(5000, healthCheck.ResponseTimeMs);
        Assert.Equal("Connection timeout", healthCheck.Details);
        Assert.Equal(1, healthCheck.ConsecutiveFailures);
    }

    [Fact]
    public void AlertAggregate_Create_WithValidData_CreatesSuccessfully()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "High CPU";
        var rule = AlertRule.Create("cpu_usage", "GreaterThan", 80.0, 60, 2);

        // Act
        var alert = AlertAggregate.Create(id, name, "CPU usage is high", "Warning", rule);

        // Assert
        Assert.NotNull(alert);
        Assert.Equal(id, alert.Id);
        Assert.Equal(name, alert.Name);
        Assert.True(alert.IsActive);
        Assert.Equal(AlertStatus.Healthy, alert.Status);
    }

    [Fact]
    public void AlertAggregate_Trigger_UpdatesStatus()
    {
        // Arrange
        var alert = AlertAggregate.Create(
            Guid.NewGuid(),
            "High CPU",
            "CPU usage is high",
            "Warning",
            AlertRule.Create("cpu_usage", "GreaterThan", 80.0, 60, 2)
        );

        // Act
        alert.Trigger("CPU usage exceeded 80%");

        // Assert
        Assert.Equal(AlertStatus.Triggered, alert.Status);
        Assert.NotNull(alert.LastTriggeredAt);
        Assert.Equal(1, alert.TriggeredCount);
    }

    [Fact]
    public void AlertAggregate_Acknowledge_UpdatesStatus()
    {
        // Arrange
        var alert = AlertAggregate.Create(
            Guid.NewGuid(),
            "High CPU",
            "CPU usage is high",
            "Warning",
            AlertRule.Create("cpu_usage", "GreaterThan", 80.0, 60, 2)
        );
        alert.Trigger("CPU usage exceeded 80%");

        // Act
        alert.Acknowledge("engineer@company.com");

        // Assert
        Assert.Equal(AlertStatus.Acknowledged, alert.Status);
    }
}
