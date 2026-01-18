using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observability.Platform.Application.Commands;
using Observability.Platform.Application.DTOs;
using Observability.Platform.Application.Queries;

namespace Observability.Platform.Api.Controllers;

/// <summary>
/// Controller para gestionar logs
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LogsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<LogsController> _logger;

    public LogsController(IMediator mediator, ILogger<LogsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Ingestar un log
    /// </summary>
    [HttpPost("ingest")]
    public async Task<ActionResult<Guid>> IngestLog([FromBody] IngestLogDto request)
    {
        _logger.LogInformation("Ingesting log from source: {Source}", request.Source);

        var command = new IngestLogCommand
        {
            Source = request.Source,
            Level = request.Level,
            Message = request.Message,
            Exception = request.Exception,
            Tags = request.Tags,
            ContextData = request.ContextData,
            Timestamp = request.Timestamp,
            TraceId = request.TraceId,
            SpanId = request.SpanId
        };

        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetLogById), new { id = result }, result);
    }

    /// <summary>
    /// Ingestar logs en batch
    /// </summary>
    [HttpPost("ingest-batch")]
    public async Task<ActionResult<int>> IngestLogsInBatch([FromBody] List<IngestLogDto> logs)
    {
        _logger.LogInformation("Ingesting {Count} logs in batch", logs.Count);

        var command = new IngestLogsInBatchCommand { Logs = logs };
        var result = await _mediator.Send(command);

        return Ok(new { ingested = result });
    }

    /// <summary>
    /// Obtener log por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<LogResponseDto>> GetLogById(Guid id)
    {
        var query = new GetLogByIdQuery(id);
        var result = await _mediator.Send(query);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Obtener logs por fuente
    /// </summary>
    [HttpGet("source/{source}")]
    public async Task<ActionResult<PaginatedDto<LogResponseDto>>> GetLogsBySource(
        string source,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 100)
    {
        var query = new GetLogsBySourceQuery
        {
            Source = source,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtener logs por nivel
    /// </summary>
    [HttpGet("level/{level}")]
    public async Task<ActionResult<PaginatedDto<LogResponseDto>>> GetLogsByLevel(
        string level,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 100)
    {
        var query = new GetLogsByLevelQuery
        {
            Level = level,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Búsqueda avanzada de logs
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<PaginatedDto<LogResponseDto>>> SearchLogs(
        [FromQuery] string? searchTerm,
        [FromQuery] string? level,
        [FromQuery] string? source,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 100)
    {
        var query = new SearchLogsQuery
        {
            SearchTerm = searchTerm,
            Level = level,
            Source = source,
            StartDate = startDate,
            EndDate = endDate,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }
}

/// <summary>
/// Controller para gestionar métricas
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MetricsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<MetricsController> _logger;

    public MetricsController(IMediator mediator, ILogger<MetricsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Ingestar una métrica
    /// </summary>
    [HttpPost("ingest")]
    public async Task<ActionResult<Guid>> IngestMetric([FromBody] IngestMetricDto request)
    {
        _logger.LogInformation("Ingesting metric: {Name}", request.Name);

        var command = new IngestMetricCommand
        {
            Name = request.Name,
            Type = request.Type,
            Value = request.Value,
            Unit = request.Unit,
            Source = request.Source,
            Tags = request.Tags,
            Metadata = request.Metadata,
            Timestamp = request.Timestamp
        };

        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetMetricById), new { id = result }, result);
    }

    /// <summary>
    /// Ingestar métricas en batch
    /// </summary>
    [HttpPost("ingest-batch")]
    public async Task<ActionResult<int>> IngestMetricsInBatch([FromBody] List<IngestMetricDto> metrics)
    {
        _logger.LogInformation("Ingesting {Count} metrics in batch", metrics.Count);

        var command = new IngestMetricsInBatchCommand { Metrics = metrics };
        var result = await _mediator.Send(command);

        return Ok(new { ingested = result });
    }

    /// <summary>
    /// Obtener métrica por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<MetricResponseDto>> GetMetricById(Guid id)
    {
        var query = new GetMetricByIdQuery(id);
        var result = await _mediator.Send(query);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Obtener métricas por nombre
    /// </summary>
    [HttpGet("name/{name}")]
    public async Task<ActionResult<PaginatedDto<MetricResponseDto>>> GetMetricsByName(
        string name,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 100)
    {
        var query = new GetMetricsByNameQuery
        {
            Name = name,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtener últimas métricas
    /// </summary>
    [HttpGet("latest")]
    public async Task<ActionResult<List<MetricResponseDto>>> GetLatestMetrics([FromQuery] int limit = 10)
    {
        var query = new GetLatestMetricsQuery { Limit = limit };
        var result = await _mediator.Send(query);

        return Ok(result);
    }
}

/// <summary>
/// Controller para gestionar health checks
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HealthChecksController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<HealthChecksController> _logger;

    public HealthChecksController(IMediator mediator, ILogger<HealthChecksController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Crear nuevo health check
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateHealthCheck([FromBody] CreateHealthCheckCommand command)
    {
        _logger.LogInformation("Creating health check for service: {ServiceName}", command.ServiceName);

        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetHealthCheckById), new { id = result }, result);
    }

    /// <summary>
    /// Obtener health check por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<HealthCheckDto>> GetHealthCheckById(Guid id)
    {
        var query = new GetHealthCheckByIdQuery(id);
        var result = await _mediator.Send(query);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Obtener health check por nombre de servicio
    /// </summary>
    [HttpGet("service/{serviceName}")]
    public async Task<ActionResult<HealthCheckDto>> GetHealthCheckByService(string serviceName)
    {
        var query = new GetHealthCheckByServiceQuery { ServiceName = serviceName };
        var result = await _mediator.Send(query);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Obtener todos los health checks
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<HealthCheckDto>>> GetAllHealthChecks()
    {
        var query = new GetAllHealthChecksQuery();
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Obtener servicios no saludables
    /// </summary>
    [HttpGet("unhealthy")]
    public async Task<ActionResult<List<HealthCheckDto>>> GetUnhealthyServices()
    {
        var query = new GetUnhealthyServicesQuery();
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Ejecutar todos los health checks
    /// </summary>
    [HttpPost("execute")]
    public async Task<ActionResult<int>> ExecuteHealthChecks()
    {
        _logger.LogInformation("Executing all health checks");

        var command = new ExecuteHealthChecksCommand();
        var result = await _mediator.Send(command);

        return Ok(new { executed = result });
    }

    /// <summary>
    /// Reportar resultado de health check
    /// </summary>
    [HttpPost("{id}/report")]
    public async Task<IActionResult> ReportHealthCheck(Guid id, [FromBody] ReportHealthCheckCommand command)
    {
        command.HealthCheckId = id;
        await _mediator.Send(command);

        return Ok();
    }
}

/// <summary>
/// Controller para gestionar alertas
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AlertsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AlertsController> _logger;

    public AlertsController(IMediator mediator, ILogger<AlertsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Crear alerta
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateAlert([FromBody] CreateAlertCommand command)
    {
        _logger.LogInformation("Creating alert: {Name}", command.Name);

        try
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetAlertById), new { id = result }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Obtener alerta por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<AlertDto>> GetAlertById(Guid id)
    {
        var query = new GetAlertByIdQuery(id);
        var result = await _mediator.Send(query);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Obtener alertas activas
    /// </summary>
    [HttpGet("active")]
    public async Task<ActionResult<List<AlertDto>>> GetActiveAlerts()
    {
        var query = new GetActiveAlertsQuery();
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Obtener alertas disparadas
    /// </summary>
    [HttpGet("triggered")]
    public async Task<ActionResult<List<AlertDto>>> GetTriggeredAlerts()
    {
        var query = new GetTriggeredAlertsQuery();
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Obtener alertas por severidad
    /// </summary>
    [HttpGet("severity/{severity}")]
    public async Task<ActionResult<List<AlertDto>>> GetAlertsBySeverity(string severity)
    {
        var query = new GetAlertsBySeverityQuery { Severity = severity };
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Disparar alerta
    /// </summary>
    [HttpPost("{id}/trigger")]
    public async Task<IActionResult> TriggerAlert(Guid id, [FromBody] TriggerAlertCommand command)
    {
        command.AlertId = id;
        await _mediator.Send(command);

        return Ok();
    }

    /// <summary>
    /// Reconocer alerta
    /// </summary>
    [HttpPost("{id}/acknowledge")]
    public async Task<IActionResult> AcknowledgeAlert(Guid id, [FromBody] AcknowledgeAlertCommand command)
    {
        command.AlertId = id;
        await _mediator.Send(command);

        return Ok();
    }

    /// <summary>
    /// Resolver alerta
    /// </summary>
    [HttpPost("{id}/resolve")]
    public async Task<IActionResult> ResolveAlert(Guid id)
    {
        var command = new ResolveAlertCommand { AlertId = id };
        await _mediator.Send(command);

        return Ok();
    }

    /// <summary>
    /// Evaluar todas las alertas
    /// </summary>
    [HttpPost("evaluate")]
    public async Task<ActionResult<int>> EvaluateAlerts()
    {
        _logger.LogInformation("Evaluating all alerts");

        var command = new EvaluateAlertsCommand();
        var result = await _mediator.Send(command);

        return Ok(new { evaluated = result });
    }
}

/// <summary>
/// Controller para dashboard y estadísticas
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(IMediator mediator, ILogger<DashboardController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Obtener estadísticas del dashboard
    /// </summary>
    [HttpGet("stats")]
    public async Task<ActionResult<DashboardStatsDto>> GetDashboardStats(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var query = new GetDashboardStatsQuery
        {
            StartDate = startDate,
            EndDate = endDate
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtener estadísticas de logs
    /// </summary>
    [HttpGet("log-stats")]
    public async Task<ActionResult<Dictionary<string, long>>> GetLogStats(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var query = new GetLogStatsQuery
        {
            StartDate = startDate,
            EndDate = endDate
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
