using Xunit;
using Microsoft.EntityFrameworkCore;
using Observability.Platform.Infrastructure.Data;
using Observability.Platform.Domain.Aggregates;

namespace Observability.Platform.Tests.Infrastructure;

public class RepositoryIntegrationTests : IAsyncLifetime
{
    private readonly ObservabilityDbContext _dbContext;
    private readonly UnitOfWork _unitOfWork;

    public RepositoryIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<ObservabilityDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new ObservabilityDbContext(options);
        _unitOfWork = new UnitOfWork(_dbContext);
    }

    public async Task InitializeAsync()
    {
        // Setup test data
        await _dbContext.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync()
    {
        await _dbContext.Database.EnsureDeletedAsync();
        await _dbContext.DisposeAsync();
    }

    [Fact]
    public async Task LogRepository_AddLog_PersistsToDatabase()
    {
        // Arrange
        var log = LogAggregate.Create(
            Guid.NewGuid(), "TestApp", "Information", "Test message"
        );

        // Act
        await _unitOfWork.LogRepository.AddAsync(log);
        await _unitOfWork.SaveChangesAsync();

        // Assert
        var retrievedLog = await _unitOfWork.LogRepository.GetByIdAsync(log.Id);
        Assert.NotNull(retrievedLog);
        Assert.Equal(log.Id, retrievedLog.Id);
        Assert.Equal("Test message", retrievedLog.Message);
    }

    [Fact]
    public async Task MetricRepository_AddMetric_PersistsToDatabase()
    {
        // Arrange
        var metric = MetricAggregate.Create(
            Guid.NewGuid(),
            "cpu_usage",
            "Gauge",
            45.5,
            "%",
            "server1"
        );

        // Act
        await _unitOfWork.MetricRepository.AddAsync(metric);
        await _unitOfWork.SaveChangesAsync();

        // Assert
        var retrievedMetric = await _unitOfWork.MetricRepository.GetByIdAsync(metric.Id);
        Assert.NotNull(retrievedMetric);
        Assert.Equal(45.5, retrievedMetric.Value);
    }

    [Fact]
    public async Task HealthCheckRepository_CreateAndUpdate_WorksCorrectly()
    {
        // Arrange
        var healthCheck = HealthCheckAggregate.Create(
            Guid.NewGuid(), "API", "http://localhost:5000/health"
        );

        // Act
        await _unitOfWork.HealthCheckRepository.AddAsync(healthCheck);
        await _unitOfWork.SaveChangesAsync();

        // Update
        healthCheck.ReportHealthCheck("Unhealthy", 5000, "Timeout");
        await _unitOfWork.HealthCheckRepository.UpdateAsync(healthCheck);
        await _unitOfWork.SaveChangesAsync();

        // Assert
        var retrieved = await _unitOfWork.HealthCheckRepository.GetByIdAsync(healthCheck.Id);
        Assert.NotNull(retrieved);
        Assert.Equal("Unhealthy", retrieved.Status.Value);
    }

    [Fact]
    public async Task AlertRepository_CreateAlert_PersistsWithRule()
    {
        // Arrange
        var rule = AlertRule.Create("cpu_usage", "GreaterThan", 80.0, 60, 2);
        var alert = AlertAggregate.Create(
            Guid.NewGuid(),
            "High CPU",
            "CPU usage is high",
            "Warning",
            rule
        );

        // Act
        await _unitOfWork.AlertRepository.AddAsync(alert);
        await _unitOfWork.SaveChangesAsync();

        // Assert
        var retrieved = await _unitOfWork.AlertRepository.GetByIdAsync(alert.Id);
        Assert.NotNull(retrieved);
        Assert.Equal("High CPU", retrieved.Name);
        Assert.Equal(80.0, retrieved.Rule.Threshold);
    }

    [Fact]
    public async Task UnitOfWork_Transaction_RollsBackOnError()
    {
        // Arrange
        var log = LogAggregate.Create(
            Guid.NewGuid(), "TestApp", "Information", "Test"
        );

        // Act
        await _unitOfWork.BeginTransactionAsync();
        await _unitOfWork.LogRepository.AddAsync(log);
        await _unitOfWork.RollbackTransactionAsync();

        // Assert
        var retrieved = await _unitOfWork.LogRepository.GetByIdAsync(log.Id);
        Assert.Null(retrieved);
    }
}
