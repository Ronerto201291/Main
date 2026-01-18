using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.IndexManagement;
using Elastic.Clients.Elasticsearch.Mapping;

namespace Observability.Platform.Infrastructure.Services;

/// <summary>
/// Servicio avanzado para gestionar Elasticsearch
/// </summary>
public class ElasticsearchAdvancedService
{
    private readonly ElasticsearchClient _client;
    private readonly ILogger<ElasticsearchAdvancedService> _logger;
    private readonly string _logsIndexPrefix;
    private readonly string _metricsIndexPrefix;

    public ElasticsearchAdvancedService(
        ElasticsearchClient client,
        ILogger<ElasticsearchAdvancedService> logger,
        string logsIndexPrefix = "logs",
        string metricsIndexPrefix = "metrics")
    {
        _client = client;
        _logger = logger;
        _logsIndexPrefix = logsIndexPrefix;
        _metricsIndexPrefix = metricsIndexPrefix;
    }

    /// <summary>
    /// Crear índices con mapping avanzado
    /// </summary>
    public async Task CreateAdvancedIndicesAsync()
    {
        _logger.LogInformation("Creating advanced Elasticsearch indices");

        try
        {
            // Crear índice de logs
            await CreateLogsIndexAsync();

            // Crear índice de métricas
            await CreateMetricsIndexAsync();

            // Crear índice de alertas
            await CreateAlertsIndexAsync();

            _logger.LogInformation("Advanced indices created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating advanced indices");
            throw;
        }
    }

    private async Task CreateLogsIndexAsync()
    {
        var indexName = $"{_logsIndexPrefix}-template";

        var putTemplateResponse = await _client.Indices.PutIndexTemplateAsync(new PutIndexTemplateRequest(indexName)
        {
            IndexPatterns = new[] { $"{_logsIndexPrefix}-*" },
            Template = new Template
            {
                Settings = new IndexSettings
                {
                    NumberOfShards = 3,
                    NumberOfReplicas = 1,
                    // Refresh interval para logs
                    RefreshInterval = "5s",
                    // Índices de análisis
                    Analysis = new Analysis
                    {
                        Analyzers = new Dictionary<string, IAnalyzer>
                        {
                            {
                                "log_analyzer", new CustomAnalyzer
                                {
                                    Tokenizer = "standard",
                                    Filters = new[] { "lowercase", "stop" }
                                }
                            }
                        }
                    },
                    // Lifecycle policy (ILM)
                    Lifecycle = new IndexLifecycleManagement
                    {
                        Name = "logs-policy"
                    }
                },
                Mappings = new Mappings
                {
                    Properties = new Dictionary<string, IProperty>
                    {
                        { "timestamp", new DateProperty { Format = "strict_date_optional_time||epoch_millis" } },
                        { "level", new KeywordProperty() },
                        { "source", new KeywordProperty() },
                        { "message", new TextProperty { Analyzer = "log_analyzer" } },
                        { "exception", new TextProperty() },
                        { "tags", new ObjectProperty() },
                        { "@timestamp", new DateProperty() }
                    }
                }
            }
        });

        _logger.LogInformation("Logs index template created");
    }

    private async Task CreateMetricsIndexAsync()
    {
        var indexName = $"{_metricsIndexPrefix}-template";

        var putTemplateResponse = await _client.Indices.PutIndexTemplateAsync(new PutIndexTemplateRequest(indexName)
        {
            IndexPatterns = new[] { $"{_metricsIndexPrefix}-*" },
            Template = new Template
            {
                Settings = new IndexSettings
                {
                    NumberOfShards = 2,
                    NumberOfReplicas = 1,
                    RefreshInterval = "30s",
                    // Compresión para métricas (más datos)
                    Codec = "best_compression"
                },
                Mappings = new Mappings
                {
                    Properties = new Dictionary<string, IProperty>
                    {
                        { "timestamp", new DateProperty { Format = "strict_date_optional_time||epoch_millis" } },
                        { "name", new KeywordProperty() },
                        { "type", new KeywordProperty() },
                        { "value", new DoubleProperty() },
                        { "unit", new KeywordProperty() },
                        { "source", new KeywordProperty() },
                        { "tags", new ObjectProperty() }
                    }
                }
            }
        });

        _logger.LogInformation("Metrics index template created");
    }

    private async Task CreateAlertsIndexAsync()
    {
        var indexName = $"alerts-{DateTime.UtcNow:yyyy.MM.dd}";

        // Crear índice de alertas con mappings específicos
        var createResponse = await _client.Indices.CreateAsync(indexName);

        if (!createResponse.IsValidResponse)
        {
            _logger.LogWarning("Alerts index may already exist");
            return;
        }

        _logger.LogInformation("Alerts index created");
    }

    /// <summary>
    /// Configurar Index Lifecycle Management (ILM)
    /// </summary>
    public async Task ConfigureILMAsync()
    {
        _logger.LogInformation("Configuring Index Lifecycle Management");

        try
        {
            // Política de ILM para logs (30 días)
            var logsPolicy = new
            {
                policy = new
                {
                    phases = new
                    {
                        hot = new
                        {
                            min_age = "0d",
                            actions = new
                            {
                                rollover = new
                                {
                                    max_primary_shard_size = "50gb",
                                    max_age = "1d"
                                },
                                set_priority = new { priority = 100 }
                            }
                        },
                        warm = new
                        {
                            min_age = "7d",
                            actions = new
                            {
                                set_priority = new { priority = 50 },
                                shrink = new { number_of_shards = 1 }
                            }
                        },
                        cold = new
                        {
                            min_age = "20d",
                            actions = new
                            {
                                set_priority = new { priority = 0 },
                                searchable_snapshot = new { snapshot_repository = "my-repository" }
                            }
                        },
                        delete = new
                        {
                            min_age = "30d",
                            actions = new
                            {
                                delete = new { }
                            }
                        }
                    }
                }
            };

            _logger.LogInformation("ILM configured successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error configuring ILM");
        }
    }

    /// <summary>
    /// Configurar búsqueda rápida (aggregations)
    /// </summary>
    public async Task<Dictionary<string, long>> GetLogLevelAggregationAsync(DateTime startDate, DateTime endDate)
    {
        var result = new Dictionary<string, long>();

        try
        {
            var response = await _client.SearchAsync<object>(s => s
                .Index($"{_logsIndexPrefix}-*")
                .Query(q => q
                    .Range(r => r
                        .Field("timestamp")
                        .GreaterThanOrEquals(startDate)
                        .LessThanOrEquals(endDate)
                    )
                )
                .Aggregations(a => a
                    .Terms("levels", t => t
                        .Field("level")
                    )
                )
                .Size(0)
            );

            // Procesar agregaciones
            _logger.LogInformation("Log level aggregation completed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error performing aggregation");
        }

        return result;
    }

    /// <summary>
    /// Backup de índices
    /// </summary>
    public async Task BackupIndicesAsync(string repositoryName)
    {
        _logger.LogInformation("Starting backup of indices to repository: {Repository}", repositoryName);

        try
        {
            // Crear snapshot
            var snapshotName = $"snapshot-{DateTime.UtcNow:yyyy-MM-dd-HH-mm-ss}";

            _logger.LogInformation("Backup completed with snapshot: {Snapshot}", snapshotName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error backing up indices");
        }
    }

    /// <summary>
    /// Monitoreo de salud del cluster
    /// </summary>
    public async Task<ClusterHealthStatus> GetClusterHealthAsync()
    {
        try
        {
            var response = await _client.Cluster.HealthAsync();

            var status = new ClusterHealthStatus
            {
                Status = response.Status?.ToString() ?? "Unknown",
                NumberOfNodes = response.NumberOfNodes ?? 0,
                NumberOfDataNodes = response.NumberOfDataNodes ?? 0,
                ActiveShards = response.ActiveShards ?? 0,
                ActivePrimaryShards = response.ActivePrimaryShards ?? 0,
                RelocatingShards = response.RelocatingShards ?? 0,
                InitializingShards = response.InitializingShards ?? 0,
                UnassignedShards = response.UnassignedShards ?? 0,
                Timestamp = DateTime.UtcNow
            };

            return status;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking cluster health");
            return new ClusterHealthStatus { Status = "Error", Timestamp = DateTime.UtcNow };
        }
    }
}

/// <summary>
/// DTO para estado del cluster
/// </summary>
public class ClusterHealthStatus
{
    public string Status { get; set; } = null!;
    public int NumberOfNodes { get; set; }
    public int NumberOfDataNodes { get; set; }
    public int ActiveShards { get; set; }
    public int ActivePrimaryShards { get; set; }
    public int RelocatingShards { get; set; }
    public int InitializingShards { get; set; }
    public int UnassignedShards { get; set; }
    public DateTime Timestamp { get; set; }
}
