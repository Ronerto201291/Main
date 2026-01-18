using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Indexing;
using Observability.Platform.Application.DTOs;
using Observability.Platform.Domain.Services;

namespace Observability.Platform.Infrastructure.Services;

/// <summary>
/// Servicio para gestionar Elasticsearch
/// </summary>
public class ElasticsearchService
{
    private readonly ElasticsearchClient _client;
    private readonly string _logsIndexPrefix;
    private readonly string _metricsIndexPrefix;

    public ElasticsearchService(string uri, string logsIndexPrefix = "logs", string metricsIndexPrefix = "metrics")
    {
        var settings = new ElasticsearchClientSettings(new Uri(uri))
            .DefaultIndex("observability");
        
        _client = new ElasticsearchClient(settings);
        _logsIndexPrefix = logsIndexPrefix;
        _metricsIndexPrefix = metricsIndexPrefix;
    }

    public async Task<bool> IndexLogAsync(LogResponseDto log)
    {
        var indexName = $"{_logsIndexPrefix}-{log.Timestamp:yyyy.MM.dd}";
        var response = await _client.IndexAsync(log, idx => idx.Index(indexName));
        return response.IsValidResponse;
    }

    public async Task<bool> IndexMetricAsync(MetricResponseDto metric)
    {
        var indexName = $"{_metricsIndexPrefix}-{metric.Timestamp:yyyy.MM.dd}";
        var response = await _client.IndexAsync(metric, idx => idx.Index(indexName));
        return response.IsValidResponse;
    }

    public async Task<bool> BulkIndexLogsAsync(IEnumerable<LogResponseDto> logs)
    {
        var bulk = new BulkRequestDescriptor();

        foreach (var log in logs)
        {
            var indexName = $"{_logsIndexPrefix}-{log.Timestamp:yyyy.MM.dd}";
            bulk.Index<LogResponseDto>(op => op.Index(indexName).Document(log));
        }

        var response = await _client.BulkAsync(bulk);
        return response.IsValidResponse;
    }

    public async Task<bool> BulkIndexMetricsAsync(IEnumerable<MetricResponseDto> metrics)
    {
        var bulk = new BulkRequestDescriptor();

        foreach (var metric in metrics)
        {
            var indexName = $"{_metricsIndexPrefix}-{metric.Timestamp:yyyy.MM.dd}";
            bulk.Index<MetricResponseDto>(op => op.Index(indexName).Document(metric));
        }

        var response = await _client.BulkAsync(bulk);
        return response.IsValidResponse;
    }

    public async Task<bool> InitializeIndicesAsync()
    {
        // Crear índices de logs
        var logsIndexName = $"{_logsIndexPrefix}-{DateTime.UtcNow:yyyy.MM.dd}";
        var logsIndexExists = await _client.Indices.ExistsAsync(logsIndexName);
        
        if (!logsIndexExists.Exists)
        {
            var logsResponse = await _client.Indices.CreateAsync(idx => idx.Index(logsIndexName));
            if (!logsResponse.IsValidResponse)
                return false;
        }

        // Crear índices de métricas
        var metricsIndexName = $"{_metricsIndexPrefix}-{DateTime.UtcNow:yyyy.MM.dd}";
        var metricsIndexExists = await _client.Indices.ExistsAsync(metricsIndexName);
        
        if (!metricsIndexExists.Exists)
        {
            var metricsResponse = await _client.Indices.CreateAsync(idx => idx.Index(metricsIndexName));
            if (!metricsResponse.IsValidResponse)
                return false;
        }

        return true;
    }
}

/// <summary>
/// Servicio de notificación para alertas
/// </summary>
public class NotificationService : INotificationService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(IHttpClientFactory httpClientFactory, ILogger<NotificationService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task SendEmailNotificationAsync(string email, string subject, string body)
    {
        _logger.LogInformation("Sending email notification to {Email} with subject: {Subject}", email, subject);
        // Implementar integración con SendGrid o similar
        await Task.CompletedTask;
    }

    public async Task SendSlackNotificationAsync(string webhookUrl, string message)
    {
        try
        {
            using var client = _httpClientFactory.CreateClient();
            var payload = new { text = message };
            var content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(payload),
                System.Text.Encoding.UTF8,
                "application/json"
            );

            var response = await client.PostAsync(webhookUrl, content);
            _logger.LogInformation("Slack notification sent with status: {StatusCode}", response.StatusCode);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending Slack notification");
        }
    }

    public async Task SendTeamsNotificationAsync(string webhookUrl, string message)
    {
        try
        {
            using var client = _httpClientFactory.CreateClient();
            var payload = new
            {
                @type = "MessageCard",
                @context = "https://schema.org/extensions",
                summary = message,
                themeColor = "FF0000",
                sections = new[]
                {
                    new { text = message }
                }
            };

            var content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(payload),
                System.Text.Encoding.UTF8,
                "application/json"
            );

            var response = await client.PostAsync(webhookUrl, content);
            _logger.LogInformation("Teams notification sent with status: {StatusCode}", response.StatusCode);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending Teams notification");
        }
    }

    public async Task SendWebhookNotificationAsync(string webhookUrl, string payload)
    {
        try
        {
            using var client = _httpClientFactory.CreateClient();
            var content = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PostAsync(webhookUrl, content);
            _logger.LogInformation("Webhook notification sent to {Url} with status: {StatusCode}", webhookUrl, response.StatusCode);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending webhook notification");
        }
    }
}
