using StackExchange.Redis;

namespace Observability.Platform.Infrastructure.Caching;

/// <summary>
/// Servicio avanzado para monitoreo y administración de Redis
/// </summary>
public class RedisMonitoringService
{
    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<RedisMonitoringService> _logger;

    public RedisMonitoringService(IConnectionMultiplexer redis, ILogger<RedisMonitoringService> logger)
    {
        _redis = redis;
        _logger = logger;
    }

    /// <summary>
    /// Obtener estadísticas de Redis
    /// </summary>
    public async Task<RedisStatistics> GetStatisticsAsync()
    {
        try
        {
            var server = _redis.GetServer(_redis.GetEndPoints().First());
            var info = await server.InfoAsync();

            var stats = new RedisStatistics
            {
                ConnectedClients = info?.FirstOrDefault()?
                    .FirstOrDefault(x => x.Key == "connected_clients")?.Value ?? 0,
                UsedMemory = info?.FirstOrDefault()?
                    .FirstOrDefault(x => x.Key == "used_memory")?.Value ?? 0,
                UsedMemoryPeak = info?.FirstOrDefault()?
                    .FirstOrDefault(x => x.Key == "used_memory_peak")?.Value ?? 0,
                TotalCommandsProcessed = info?.FirstOrDefault()?
                    .FirstOrDefault(x => x.Key == "total_commands_processed")?.Value ?? 0,
                KeysCount = await GetKeysCountAsync(),
                Timestamp = DateTime.UtcNow
            };

            _logger.LogInformation("Redis statistics retrieved successfully");
            return stats;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving Redis statistics");
            throw;
        }
    }

    /// <summary>
    /// Obtener número de keys en la base de datos
    /// </summary>
    private async Task<long> GetKeysCountAsync()
    {
        try
        {
            var server = _redis.GetServer(_redis.GetEndPoints().First());
            var dbSize = await server.DatabaseSizeAsync();
            return dbSize;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting keys count");
            return 0;
        }
    }

    /// <summary>
    /// Configurar política de evicción
    /// </summary>
    public async Task ConfigureEvictionPolicyAsync(EvictionPolicy policy = EvictionPolicy.AllKeysLru, long maxMemoryBytes = 536870912) // 512MB default
    {
        try
        {
            var server = _redis.GetServer(_redis.GetEndPoints().First());

            // Configurar maxmemory
            await server.ConfigSetAsync("maxmemory", maxMemoryBytes.ToString());

            // Configurar política de evicción
            await server.ConfigSetAsync("maxmemory-policy", policy.ToString().ToLower());

            _logger.LogInformation("Eviction policy configured: {Policy}, Max Memory: {Memory}MB", 
                policy, maxMemoryBytes / (1024 * 1024));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error configuring eviction policy");
        }
    }

    /// <summary>
    /// Monitorear y limpiar keys expiradas
    /// </summary>
    public async Task CleanupExpiredKeysAsync()
    {
        try
        {
            var server = _redis.GetServer(_redis.GetEndPoints().First());

            // Redis automáticamente limpia keys expiradas
            // Este método es más para logging y monitoreo
            _logger.LogInformation("Starting cleanup of expired keys");

            var stats = await GetStatisticsAsync();
            _logger.LogInformation("Current cache status - Keys: {KeysCount}, Memory: {Memory}MB",
                stats.KeysCount, stats.UsedMemory / (1024 * 1024));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during cleanup");
        }
    }

    /// <summary>
    /// Obtener patrón de keys
    /// </summary>
    public async Task<List<string>> GetKeysByPatternAsync(string pattern)
    {
        var keys = new List<string>();

        try
        {
            var server = _redis.GetServer(_redis.GetEndPoints().First());
            var redisKeys = server.Keys(pattern: pattern);

            foreach (var key in redisKeys)
            {
                keys.Add(key.ToString());
            }

            _logger.LogInformation("Found {KeyCount} keys matching pattern: {Pattern}", keys.Count, pattern);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting keys by pattern");
        }

        return keys;
    }

    /// <summary>
    /// Análisis de fragmentación
    /// </summary>
    public async Task<MemoryFragmentationInfo> GetMemoryFragmentationAsync()
    {
        try
        {
            var server = _redis.GetServer(_redis.GetEndPoints().First());
            var info = await server.InfoAsync();

            var memorySection = info?.FirstOrDefault(x => x.Key == "memory");
            var usedMemory = memorySection?.FirstOrDefault(x => x.Key == "used_memory")?.Value ?? 1;
            var usedMemoryRss = memorySection?.FirstOrDefault(x => x.Key == "used_memory_rss")?.Value ?? usedMemory;
            var memoryFragmentationRatio = usedMemoryRss / (double)usedMemory;

            return new MemoryFragmentationInfo
            {
                UsedMemory = usedMemory,
                UsedMemoryRss = usedMemoryRss,
                FragmentationRatio = memoryFragmentationRatio,
                IsFragmented = memoryFragmentationRatio > 1.5,
                Timestamp = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error analyzing memory fragmentation");
            throw;
        }
    }
}

/// <summary>
/// DTO para estadísticas de Redis
/// </summary>
public class RedisStatistics
{
    public long ConnectedClients { get; set; }
    public long UsedMemory { get; set; }
    public long UsedMemoryPeak { get; set; }
    public long TotalCommandsProcessed { get; set; }
    public long KeysCount { get; set; }
    public DateTime Timestamp { get; set; }
}

/// <summary>
/// DTO para información de fragmentación
/// </summary>
public class MemoryFragmentationInfo
{
    public long UsedMemory { get; set; }
    public long UsedMemoryRss { get; set; }
    public double FragmentationRatio { get; set; }
    public bool IsFragmented { get; set; }
    public DateTime Timestamp { get; set; }
}

/// <summary>
/// Políticas de evicción en Redis
/// </summary>
public enum EvictionPolicy
{
    NoEviction,           // No evict keys
    AllKeysLru,          // Evict any key using LRU algorithm
    AllKeysLfu,          // Evict any key using LFU algorithm
    VolatileLru,         // Evict keys with TTL using LRU
    VolatileLfu,         // Evict keys with TTL using LFU
    VolatileTtl,         // Evict keys with shortest TTL
    VolatileRandom,      // Evict random keys with TTL
    AllKeysRandom        // Evict random keys
}
