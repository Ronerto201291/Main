using Observability.Platform.Domain.Aggregates;

namespace Observability.Platform.Domain.Repositories;

/// <summary>
/// Interfaz base para repositorios
/// </summary>
public interface IRepository<TAggregateRoot, TId> where TAggregateRoot : class where TId : notnull
{
    Task<TAggregateRoot?> GetByIdAsync(TId id);
    Task AddAsync(TAggregateRoot aggregateRoot);
    Task UpdateAsync(TAggregateRoot aggregateRoot);
    Task DeleteAsync(TId id);
    Task<bool> ExistsAsync(TId id);
}

/// <summary>
/// Repositorio para LogAggregate
/// </summary>
public interface ILogRepository : IRepository<LogAggregate, Guid>
{
    Task<IEnumerable<LogAggregate>> GetBySourceAsync(string source);
    Task<IEnumerable<LogAggregate>> GetByLevelAsync(string level);
    Task<IEnumerable<LogAggregate>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<LogAggregate>> GetUnprocessedAsync();
    Task<long> CountBySourceAsync(string source);
}

/// <summary>
/// Repositorio para MetricAggregate
/// </summary>
public interface IMetricRepository : IRepository<MetricAggregate, Guid>
{
    Task<IEnumerable<MetricAggregate>> GetByNameAsync(string name);
    Task<IEnumerable<MetricAggregate>> GetBySourceAsync(string source);
    Task<IEnumerable<MetricAggregate>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<MetricAggregate?> GetLatestByNameAsync(string name);
    Task<IEnumerable<MetricAggregate>> GetByTagAsync(string tagKey, string tagValue);
}

/// <summary>
/// Repositorio para HealthCheckAggregate
/// </summary>
public interface IHealthCheckRepository : IRepository<HealthCheckAggregate, Guid>
{
    Task<HealthCheckAggregate?> GetByServiceNameAsync(string serviceName);
    Task<IEnumerable<HealthCheckAggregate>> GetAllAsync();
    Task<IEnumerable<HealthCheckAggregate>> GetUnhealthyAsync();
    Task<IEnumerable<HealthCheckAggregate>> GetByStatusAsync(string status);
}

/// <summary>
/// Repositorio para AlertAggregate
/// </summary>
public interface IAlertRepository : IRepository<AlertAggregate, Guid>
{
    Task<IEnumerable<AlertAggregate>> GetActiveAlertsAsync();
    Task<IEnumerable<AlertAggregate>> GetByNameAsync(string name);
    Task<IEnumerable<AlertAggregate>> GetBySeverityAsync(string severity);
    Task<IEnumerable<AlertAggregate>> GetTriggeredAlertsAsync();
    Task<AlertAggregate?> GetByNameUniqueAsync(string name);
}

/// <summary>
/// Unit of Work Pattern
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    ILogRepository LogRepository { get; }
    IMetricRepository MetricRepository { get; }
    IHealthCheckRepository HealthCheckRepository { get; }
    IAlertRepository AlertRepository { get; }

    Task<int> SaveChangesAsync();
    Task<bool> BeginTransactionAsync();
    Task<bool> CommitTransactionAsync();
    Task<bool> RollbackTransactionAsync();
}
