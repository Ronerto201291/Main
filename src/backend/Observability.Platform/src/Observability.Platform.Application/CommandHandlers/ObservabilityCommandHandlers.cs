using MediatR;
using Observability.Platform.Application.Commands;
using Observability.Platform.Domain.Aggregates;
using Observability.Platform.Domain.Repositories;
using Observability.Platform.Domain.Services;

namespace Observability.Platform.Application.CommandHandlers;

/// <summary>
/// Handler para IngestLogCommand
/// </summary>
public class IngestLogCommandHandler : IRequestHandler<IngestLogCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;

    public IngestLogCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(IngestLogCommand request, CancellationToken cancellationToken)
    {
        var logId = Guid.NewGuid();

        var log = LogAggregate.Create(
            logId,
            request.Source,
            request.Level,
            request.Message,
            request.Exception,
            request.Tags,
            request.ContextData,
            request.Timestamp,
            request.TraceId,
            request.SpanId
        );

        await _unitOfWork.LogRepository.AddAsync(log);
        await _unitOfWork.SaveChangesAsync();

        return logId;
    }
}

/// <summary>
/// Handler para IngestLogsInBatchCommand
/// </summary>
public class IngestLogsInBatchCommandHandler : IRequestHandler<IngestLogsInBatchCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;

    public IngestLogsInBatchCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(IngestLogsInBatchCommand request, CancellationToken cancellationToken)
    {
        int count = 0;

        foreach (var logDto in request.Logs)
        {
            var log = LogAggregate.Create(
                Guid.NewGuid(),
                logDto.Source,
                logDto.Level,
                logDto.Message,
                logDto.Exception,
                logDto.Tags,
                logDto.ContextData,
                logDto.Timestamp,
                logDto.TraceId,
                logDto.SpanId
            );

            await _unitOfWork.LogRepository.AddAsync(log);
            count++;
        }

        await _unitOfWork.SaveChangesAsync();
        return count;
    }
}

/// <summary>
/// Handler para IngestMetricCommand
/// </summary>
public class IngestMetricCommandHandler : IRequestHandler<IngestMetricCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;

    public IngestMetricCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(IngestMetricCommand request, CancellationToken cancellationToken)
    {
        var metricId = Guid.NewGuid();

        var metric = MetricAggregate.Create(
            metricId,
            request.Name,
            request.Type,
            request.Value,
            request.Unit,
            request.Source,
            request.Tags,
            request.Metadata,
            request.Timestamp
        );

        await _unitOfWork.MetricRepository.AddAsync(metric);
        await _unitOfWork.SaveChangesAsync();

        return metricId;
    }
}

/// <summary>
/// Handler para IngestMetricsInBatchCommand
/// </summary>
public class IngestMetricsInBatchCommandHandler : IRequestHandler<IngestMetricsInBatchCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;

    public IngestMetricsInBatchCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(IngestMetricsInBatchCommand request, CancellationToken cancellationToken)
    {
        int count = 0;

        foreach (var metricDto in request.Metrics)
        {
            var metric = MetricAggregate.Create(
                Guid.NewGuid(),
                metricDto.Name,
                metricDto.Type,
                metricDto.Value,
                metricDto.Unit,
                metricDto.Source,
                metricDto.Tags,
                metricDto.Metadata,
                metricDto.Timestamp
            );

            await _unitOfWork.MetricRepository.AddAsync(metric);
            count++;
        }

        await _unitOfWork.SaveChangesAsync();
        return count;
    }
}

/// <summary>
/// Handler para CreateAlertCommand
/// </summary>
public class CreateAlertCommandHandler : IRequestHandler<CreateAlertCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateAlertCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateAlertCommand request, CancellationToken cancellationToken)
    {
        // Validar que no exista una alerta con el mismo nombre
        var existingAlert = await _unitOfWork.AlertRepository.GetByNameUniqueAsync(request.Name);
        if (existingAlert != null)
            throw new InvalidOperationException($"Alert with name '{request.Name}' already exists");

        var alertId = Guid.NewGuid();

        var rule = Domain.Aggregates.AlertRule.Create(
            request.MetricName,
            request.Operator,
            request.Threshold,
            request.EvaluationIntervalSeconds,
            request.DatapointsToAlarm
        );

        var channels = Domain.Aggregates.NotificationChannels.Create(
            request.EmailNotification,
            request.SlackNotification,
            request.TeamsNotification,
            false,
            request.WebhookUrl
        );

        var alert = AlertAggregate.Create(
            alertId,
            request.Name,
            request.Description,
            request.Severity,
            rule,
            channels
        );

        await _unitOfWork.AlertRepository.AddAsync(alert);
        await _unitOfWork.SaveChangesAsync();

        return alertId;
    }
}

/// <summary>
/// Handler para TriggerAlertCommand
/// </summary>
public class TriggerAlertCommandHandler : IRequestHandler<TriggerAlertCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public TriggerAlertCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(TriggerAlertCommand request, CancellationToken cancellationToken)
    {
        var alert = await _unitOfWork.AlertRepository.GetByIdAsync(request.AlertId);
        if (alert == null)
            throw new InvalidOperationException($"Alert with ID '{request.AlertId}' not found");

        alert.Trigger(request.Reason);

        await _unitOfWork.AlertRepository.UpdateAsync(alert);
        await _unitOfWork.SaveChangesAsync();
    }
}

/// <summary>
/// Handler para AcknowledgeAlertCommand
/// </summary>
public class AcknowledgeAlertCommandHandler : IRequestHandler<AcknowledgeAlertCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public AcknowledgeAlertCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(AcknowledgeAlertCommand request, CancellationToken cancellationToken)
    {
        var alert = await _unitOfWork.AlertRepository.GetByIdAsync(request.AlertId);
        if (alert == null)
            throw new InvalidOperationException($"Alert with ID '{request.AlertId}' not found");

        alert.Acknowledge(request.AcknowledgedBy);

        await _unitOfWork.AlertRepository.UpdateAsync(alert);
        await _unitOfWork.SaveChangesAsync();
    }
}

/// <summary>
/// Handler para ResolveAlertCommand
/// </summary>
public class ResolveAlertCommandHandler : IRequestHandler<ResolveAlertCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public ResolveAlertCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(ResolveAlertCommand request, CancellationToken cancellationToken)
    {
        var alert = await _unitOfWork.AlertRepository.GetByIdAsync(request.AlertId);
        if (alert == null)
            throw new InvalidOperationException($"Alert with ID '{request.AlertId}' not found");

        alert.Resolve();

        await _unitOfWork.AlertRepository.UpdateAsync(alert);
        await _unitOfWork.SaveChangesAsync();
    }
}

/// <summary>
/// Handler para CreateHealthCheckCommand
/// </summary>
public class CreateHealthCheckCommandHandler : IRequestHandler<CreateHealthCheckCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateHealthCheckCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateHealthCheckCommand request, CancellationToken cancellationToken)
    {
        var healthCheckId = Guid.NewGuid();

        var healthCheck = HealthCheckAggregate.Create(
            healthCheckId,
            request.ServiceName,
            request.Endpoint
        );

        await _unitOfWork.HealthCheckRepository.AddAsync(healthCheck);
        await _unitOfWork.SaveChangesAsync();

        return healthCheckId;
    }
}

/// <summary>
/// Handler para ExecuteHealthChecksCommand
/// </summary>
public class ExecuteHealthChecksCommandHandler : IRequestHandler<ExecuteHealthChecksCommand, int>
{
    private readonly IHealthCheckService _healthCheckService;

    public ExecuteHealthChecksCommandHandler(IHealthCheckService healthCheckService)
    {
        _healthCheckService = healthCheckService;
    }

    public async Task<int> Handle(ExecuteHealthChecksCommand request, CancellationToken cancellationToken)
    {
        await _healthCheckService.AggregateHealthStatusAsync();
        return 1;
    }
}

/// <summary>
/// Handler para EvaluateAlertsCommand
/// </summary>
public class EvaluateAlertsCommandHandler : IRequestHandler<EvaluateAlertsCommand, int>
{
    private readonly IAlertEvaluationService _alertEvaluationService;

    public EvaluateAlertsCommandHandler(IAlertEvaluationService alertEvaluationService)
    {
        _alertEvaluationService = alertEvaluationService;
    }

    public async Task<int> Handle(EvaluateAlertsCommand request, CancellationToken cancellationToken)
    {
        await _alertEvaluationService.EvaluateActiveAlertsAsync(cancellationToken);
        return 1;
    }
}

/// <summary>
/// Handler para ReportHealthCheckCommand
/// </summary>
public class ReportHealthCheckCommandHandler : IRequestHandler<ReportHealthCheckCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public ReportHealthCheckCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(ReportHealthCheckCommand request, CancellationToken cancellationToken)
    {
        var healthCheck = await _unitOfWork.HealthCheckRepository.GetByIdAsync(request.HealthCheckId);
        if (healthCheck == null)
            throw new InvalidOperationException($"HealthCheck with ID '{request.HealthCheckId}' not found");

        healthCheck.ReportHealthCheck(request.Status, request.ResponseTimeMs, request.Details, request.Metadata);
        await _unitOfWork.HealthCheckRepository.UpdateAsync(healthCheck);
        await _unitOfWork.SaveChangesAsync();
    }
}
