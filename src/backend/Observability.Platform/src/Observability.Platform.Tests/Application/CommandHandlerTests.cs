using Xunit;
using Moq;
using Observability.Platform.Application.Commands;
using Observability.Platform.Application.CommandHandlers;
using Observability.Platform.Domain.Repositories;

namespace Observability.Platform.Tests.Application;

public class CommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;

    public CommandHandlerTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();
    }

    [Fact]
    public async Task IngestLogCommandHandler_Handle_WithValidCommand_IngestsLog()
    {
        // Arrange
        var handler = new IngestLogCommandHandler(_mockUnitOfWork.Object);
        var command = new IngestLogCommand
        {
            Source = "TestApp",
            Level = "Information",
            Message = "Test log message"
        };

        _mockUnitOfWork.Setup(x => x.LogRepository.AddAsync(It.IsAny<object>()))
            .Returns(Task.CompletedTask);
        _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, result);
        _mockUnitOfWork.Verify(x => x.LogRepository.AddAsync(It.IsAny<object>()), Times.Once);
        _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task IngestMetricCommandHandler_Handle_WithValidCommand_IngestsMetric()
    {
        // Arrange
        var handler = new IngestMetricCommandHandler(_mockUnitOfWork.Object);
        var command = new IngestMetricCommand
        {
            Name = "cpu_usage",
            Type = "Gauge",
            Value = 45.5,
            Unit = "%",
            Source = "server1"
        };

        _mockUnitOfWork.Setup(x => x.MetricRepository.AddAsync(It.IsAny<object>()))
            .Returns(Task.CompletedTask);
        _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, result);
        _mockUnitOfWork.Verify(x => x.MetricRepository.AddAsync(It.IsAny<object>()), Times.Once);
    }

    [Fact]
    public async Task CreateAlertCommandHandler_Handle_WithDuplicateName_ThrowsException()
    {
        // Arrange
        var handler = new CreateAlertCommandHandler(_mockUnitOfWork.Object);
        var command = new CreateAlertCommand
        {
            Name = "Existing Alert",
            Description = "Test alert",
            Severity = "Warning",
            MetricName = "cpu_usage",
            Operator = "GreaterThan",
            Threshold = 80.0,
            EvaluationIntervalSeconds = 60,
            DatapointsToAlarm = 2
        };

        _mockUnitOfWork.Setup(x => x.AlertRepository.GetByNameUniqueAsync(It.IsAny<string>()))
            .ReturnsAsync(new Domain.Aggregates.AlertAggregate()); // Simulate existing alert

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.Handle(command, CancellationToken.None)
        );
    }
}
