using Xunit;
using Observability.Platform.Domain.ValueObjects;

namespace Observability.Platform.Tests.Domain;

public class ValueObjectTests
{
    [Fact]
    public void LogLevel_Create_WithValidLevel_ReturnsCorrectInstance()
    {
        // Arrange & Act
        var logLevel = LogLevel.Create("error");

        // Assert
        Assert.NotNull(logLevel);
        Assert.Equal("Error", logLevel.Value);
    }

    [Fact]
    public void LogLevel_Create_WithInvalidLevel_ThrowsException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => LogLevel.Create("invalid"));
    }

    [Fact]
    public void MetricType_Create_WithValidType_ReturnsCorrectInstance()
    {
        // Arrange & Act
        var metricType = MetricType.Create("gauge");

        // Assert
        Assert.NotNull(metricType);
        Assert.Equal("Gauge", metricType.Value);
    }

    [Fact]
    public void HealthStatus_Create_WithValidStatus_ReturnsCorrectInstance()
    {
        // Arrange & Act
        var status = HealthStatus.Create("healthy");

        // Assert
        Assert.NotNull(status);
        Assert.Equal("Healthy", status.Value);
    }

    [Fact]
    public void Tags_Create_WithValidTags_ReturnsCorrectInstance()
    {
        // Arrange
        var tags = new Dictionary<string, string> { { "environment", "production" } };

        // Act
        var tagObject = Tags.Create(tags);

        // Assert
        Assert.NotNull(tagObject);
        Assert.Equal("production", tagObject.Values["environment"]);
    }

    [Fact]
    public void AlertSeverity_Create_WithValidSeverity_ReturnsCorrectInstance()
    {
        // Arrange & Act
        var severity = AlertSeverity.Create("critical");

        // Assert
        Assert.NotNull(severity);
        Assert.Equal("Critical", severity.Value);
        Assert.Equal(3, severity.Level);
    }

    [Fact]
    public void AlertRule_Create_WithValidOperator_ReturnsCorrectInstance()
    {
        // Arrange & Act
        var rule = AlertRule.Create("cpu_usage", "GreaterThan", 80.0, 60, 2);

        // Assert
        Assert.NotNull(rule);
        Assert.Equal("cpu_usage", rule.MetricName);
        Assert.Equal("GreaterThan", rule.Operator);
        Assert.Equal(80.0, rule.Threshold);
    }

    [Fact]
    public void AlertRule_Evaluate_WithGreaterThanOperator_EvaluatesCorrectly()
    {
        // Arrange
        var rule = AlertRule.Create("cpu_usage", "GreaterThan", 80.0, 60, 2);

        // Act & Assert
        Assert.True(rule.Evaluate(85.0));
        Assert.False(rule.Evaluate(75.0));
        Assert.False(rule.Evaluate(80.0));
    }

    [Fact]
    public void AlertRule_Evaluate_WithLessThanOperator_EvaluatesCorrectly()
    {
        // Arrange
        var rule = AlertRule.Create("memory_free", "LessThan", 10.0, 60, 2);

        // Act & Assert
        Assert.True(rule.Evaluate(5.0));
        Assert.False(rule.Evaluate(15.0));
    }
}
