using Microsoft.EntityFrameworkCore;
using Observability.Platform.Domain.Aggregates;
using Observability.Platform.Domain.Repositories;

namespace Observability.Platform.Infrastructure.Repositories;

/// <summary>
/// Implementación base de repositorio
/// </summary>
public abstract class RepositoryBase<T, TId> : IRepository<T, TId> where T : class where TId : notnull
{
    protected readonly ObservabilityDbContext _dbContext;

    protected RepositoryBase(ObservabilityDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public virtual async Task<T?> GetByIdAsync(TId id)
    {
        return await _dbContext.Set<T>().FindAsync(id);
    }

    public virtual async Task AddAsync(T entity)
    {
        await _dbContext.Set<T>().AddAsync(entity);
    }

    public virtual async Task UpdateAsync(T entity)
    {
        _dbContext.Set<T>().Update(entity);
        await Task.CompletedTask;
    }

    public virtual async Task DeleteAsync(TId id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _dbContext.Set<T>().Remove(entity);
        }
    }

    public virtual async Task<bool> ExistsAsync(TId id)
    {
        return await _dbContext.Set<T>().AnyAsync(e => EF.Property<TId>(e, "Id").Equals(id));
    }
}

/// <summary>
/// Repositorio para LogAggregate
/// </summary>
public class LogRepository : RepositoryBase<LogAggregate, Guid>, ILogRepository
{
    public LogRepository(ObservabilityDbContext dbContext) : base(dbContext) { }

    public async Task<IEnumerable<LogAggregate>> GetBySourceAsync(string source)
    {
        return await _dbContext.Logs
            .Where(l => l.Source == source)
            .OrderByDescending(l => l.Timestamp)
            .ToListAsync();
    }

    public async Task<IEnumerable<LogAggregate>> GetByLevelAsync(string level)
    {
        return await _dbContext.Logs
            .Where(l => l.Level.Value == level)
            .OrderByDescending(l => l.Timestamp)
            .ToListAsync();
    }

    public async Task<IEnumerable<LogAggregate>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbContext.Logs
            .Where(l => l.Timestamp >= startDate && l.Timestamp <= endDate)
            .OrderByDescending(l => l.Timestamp)
            .ToListAsync();
    }

    public async Task<IEnumerable<LogAggregate>> GetUnprocessedAsync()
    {
        return await _dbContext.Logs
            .Where(l => !l.IsProcessed)
            .OrderBy(l => l.Timestamp)
            .ToListAsync();
    }

    public async Task<long> CountBySourceAsync(string source)
    {
        return await _dbContext.Logs.CountAsync(l => l.Source == source);
    }
}

/// <summary>
/// Repositorio para MetricAggregate
/// </summary>
public class MetricRepository : RepositoryBase<MetricAggregate, Guid>, IMetricRepository
{
    public MetricRepository(ObservabilityDbContext dbContext) : base(dbContext) { }

    public async Task<IEnumerable<MetricAggregate>> GetByNameAsync(string name)
    {
        return await _dbContext.Metrics
            .Where(m => m.Name == name)
            .OrderByDescending(m => m.Timestamp)
            .ToListAsync();
    }

    public async Task<IEnumerable<MetricAggregate>> GetBySourceAsync(string source)
    {
        return await _dbContext.Metrics
            .Where(m => m.Source == source)
            .OrderByDescending(m => m.Timestamp)
            .ToListAsync();
    }

    public async Task<IEnumerable<MetricAggregate>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbContext.Metrics
            .Where(m => m.Timestamp >= startDate && m.Timestamp <= endDate)
            .OrderByDescending(m => m.Timestamp)
            .ToListAsync();
    }

    public async Task<MetricAggregate?> GetLatestByNameAsync(string name)
    {
        return await _dbContext.Metrics
            .Where(m => m.Name == name)
            .OrderByDescending(m => m.Timestamp)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<MetricAggregate>> GetByTagAsync(string tagKey, string tagValue)
    {
        return await _dbContext.Metrics
            .AsEnumerable()
            .Where(m => m.Tags.Values.ContainsKey(tagKey) && m.Tags.Values[tagKey] == tagValue)
            .OrderByDescending(m => m.Timestamp)
            .ToListAsync();
    }
}

/// <summary>
/// Repositorio para HealthCheckAggregate
/// </summary>
public class HealthCheckRepository : RepositoryBase<HealthCheckAggregate, Guid>, IHealthCheckRepository
{
    public HealthCheckRepository(ObservabilityDbContext dbContext) : base(dbContext) { }

    public async Task<HealthCheckAggregate?> GetByServiceNameAsync(string serviceName)
    {
        return await _dbContext.HealthChecks
            .FirstOrDefaultAsync(h => h.ServiceName == serviceName);
    }

    public async Task<IEnumerable<HealthCheckAggregate>> GetAllAsync()
    {
        return await _dbContext.HealthChecks
            .OrderBy(h => h.ServiceName)
            .ToListAsync();
    }

    public async Task<IEnumerable<HealthCheckAggregate>> GetUnhealthyAsync()
    {
        return await _dbContext.HealthChecks
            .Where(h => h.IsUnhealthy)
            .OrderBy(h => h.ServiceName)
            .ToListAsync();
    }

    public async Task<IEnumerable<HealthCheckAggregate>> GetByStatusAsync(string status)
    {
        return await _dbContext.HealthChecks
            .Where(h => h.Status.Value == status)
            .OrderBy(h => h.ServiceName)
            .ToListAsync();
    }
}

/// <summary>
/// Repositorio para AlertAggregate
/// </summary>
public class AlertRepository : RepositoryBase<AlertAggregate, Guid>, IAlertRepository
{
    public AlertRepository(ObservabilityDbContext dbContext) : base(dbContext) { }

    public async Task<IEnumerable<AlertAggregate>> GetActiveAlertsAsync()
    {
        return await _dbContext.Alerts
            .Where(a => a.IsActive)
            .OrderByDescending(a => a.Severity.Level)
            .ToListAsync();
    }

    public async Task<IEnumerable<AlertAggregate>> GetByNameAsync(string name)
    {
        return await _dbContext.Alerts
            .Where(a => a.Name.Contains(name))
            .OrderBy(a => a.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<AlertAggregate>> GetBySeverityAsync(string severity)
    {
        return await _dbContext.Alerts
            .Where(a => a.Severity.Value == severity)
            .OrderByDescending(a => a.UpdatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<AlertAggregate>> GetTriggeredAlertsAsync()
    {
        return await _dbContext.Alerts
            .Where(a => a.Status == AlertStatus.Triggered)
            .OrderByDescending(a => a.LastTriggeredAt)
            .ToListAsync();
    }

    public async Task<AlertAggregate?> GetByNameUniqueAsync(string name)
    {
        return await _dbContext.Alerts
            .FirstOrDefaultAsync(a => a.Name == name);
    }
}
