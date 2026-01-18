using StackExchange.Redis;
using System.Text.Json;

namespace Observability.Platform.Infrastructure.Caching;

/// <summary>
/// Servicio de caché distribuido usando Redis
/// </summary>
public interface ICacheService
{
    Task<T?> GetAsync<T>(string key);
    Task SetAsync<T>(string key, T value, TimeSpan? expiration = null);
    Task RemoveAsync(string key);
    Task<bool> ExistsAsync(string key);
    Task ClearAsync();
}

/// <summary>
/// Implementación de caché con Redis
/// </summary>
public class RedisCacheService : ICacheService
{
    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<RedisCacheService> _logger;
    private IDatabase _db => _redis.GetDatabase();

    public RedisCacheService(IConnectionMultiplexer redis, ILogger<RedisCacheService> logger)
    {
        _redis = redis;
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        try
        {
            var value = await _db.StringGetAsync(key);
            
            if (!value.HasValue)
                return default;

            return JsonSerializer.Deserialize<T>(value.ToString());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving cache key: {Key}", key);
            return default;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
    {
        try
        {
            var serialized = JsonSerializer.Serialize(value);
            await _db.StringSetAsync(key, serialized, expiration);
            _logger.LogDebug("Cache set for key: {Key}", key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting cache key: {Key}", key);
        }
    }

    public async Task RemoveAsync(string key)
    {
        try
        {
            await _db.KeyDeleteAsync(key);
            _logger.LogDebug("Cache removed for key: {Key}", key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing cache key: {Key}", key);
        }
    }

    public async Task<bool> ExistsAsync(string key)
    {
        try
        {
            return await _db.KeyExistsAsync(key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking cache key existence: {Key}", key);
            return false;
        }
    }

    public async Task ClearAsync()
    {
        try
        {
            var endpoints = _redis.GetEndPoints();
            
            foreach (var endpoint in endpoints)
            {
                var server = _redis.GetServer(endpoint);
                await server.FlushDatabaseAsync();
            }
            
            _logger.LogInformation("Cache cleared");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing cache");
        }
    }
}

/// <summary>
/// Estrategia de caché para diferentes tipos de datos
/// </summary>
public static class CacheKeys
{
    private const string Prefix = "obs:";

    // Dashboard
    public static string DashboardStats(DateTime? date = null) 
        => $"{Prefix}dashboard:stats:{date:yyyy-MM-dd}";

    // Logs
    public static string LogsBySource(string source) 
        => $"{Prefix}logs:source:{source}";

    public static string LogsByLevel(string level) 
        => $"{Prefix}logs:level:{level}";

    // Metrics
    public static string LatestMetrics 
        => $"{Prefix}metrics:latest";

    public static string MetricsByName(string name) 
        => $"{Prefix}metrics:name:{name}";

    // Health Checks
    public static string AllHealthChecks 
        => $"{Prefix}healthchecks:all";

    public static string UnhealthyServices 
        => $"{Prefix}healthchecks:unhealthy";

    // Alerts
    public static string ActiveAlerts 
        => $"{Prefix}alerts:active";

    public static string TriggeredAlerts 
        => $"{Prefix}alerts:triggered";

    // Auth
    public static string UserToken(string userId) 
        => $"{Prefix}auth:token:{userId}";
}
