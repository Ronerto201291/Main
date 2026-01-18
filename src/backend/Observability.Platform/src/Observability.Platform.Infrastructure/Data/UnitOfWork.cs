using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Observability.Platform.Domain.Repositories;

namespace Observability.Platform.Infrastructure.Data;

/// <summary>
/// Implementación de Unit of Work
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ObservabilityDbContext _dbContext;
    private IDbContextTransaction? _transaction;
    private ILogRepository? _logRepository;
    private IMetricRepository? _metricRepository;
    private IHealthCheckRepository? _healthCheckRepository;
    private IAlertRepository? _alertRepository;

    public UnitOfWork(ObservabilityDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public ILogRepository LogRepository => _logRepository ??= new Infrastructure.Repositories.LogRepository(_dbContext);

    public IMetricRepository MetricRepository => _metricRepository ??= new Infrastructure.Repositories.MetricRepository(_dbContext);

    public IHealthCheckRepository HealthCheckRepository => _healthCheckRepository ??= new Infrastructure.Repositories.HealthCheckRepository(_dbContext);

    public IAlertRepository AlertRepository => _alertRepository ??= new Infrastructure.Repositories.AlertRepository(_dbContext);

    public async Task<int> SaveChangesAsync()
    {
        return await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> BeginTransactionAsync()
    {
        _transaction = await _dbContext.Database.BeginTransactionAsync();
        return true;
    }

    public async Task<bool> CommitTransactionAsync()
    {
        try
        {
            await _dbContext.SaveChangesAsync();
            await _transaction?.CommitAsync()!;
            return true;
        }
        catch
        {
            await RollbackTransactionAsync();
            throw;
        }
        finally
        {
            _transaction?.Dispose();
            _transaction = null;
        }
    }

    public async Task<bool> RollbackTransactionAsync()
    {
        try
        {
            await _transaction?.RollbackAsync()!;
            return true;
        }
        finally
        {
            _transaction?.Dispose();
            _transaction = null;
        }
    }

    public async ValueTask DisposeAsync()
    {
        _transaction?.Dispose();
        await _dbContext.DisposeAsync();
    }
}
