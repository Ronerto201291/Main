using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observability.Platform.Infrastructure.Backup;
using Observability.Platform.Infrastructure.Caching;
using Observability.Platform.Infrastructure.Services;

namespace Observability.Platform.Api.Controllers;

/// <summary>
/// Controller para administración y monitoreo de infraestructura
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminPolicy")]
public class AdminController : ControllerBase
{
    private readonly BackupAndRecoveryService _backupService;
    private readonly RedisMonitoringService _redisMonitoringService;
    private readonly ElasticsearchAdvancedService _elasticsearchService;
    private readonly ILogger<AdminController> _logger;

    public AdminController(
        BackupAndRecoveryService backupService,
        RedisMonitoringService redisMonitoringService,
        ElasticsearchAdvancedService elasticsearchService,
        ILogger<AdminController> logger)
    {
        _backupService = backupService;
        _redisMonitoringService = redisMonitoringService;
        _elasticsearchService = elasticsearchService;
        _logger = logger;
    }

    /// <summary>
    /// Crear backup completo
    /// </summary>
    [HttpPost("backup/full")]
    public async Task<ActionResult<BackupResult>> CreateFullBackup()
    {
        _logger.LogInformation("User {User} requested full backup", User.Identity?.Name);

        var result = await _backupService.CreateFullBackupAsync();
        return Ok(result);
    }

    /// <summary>
    /// Crear backup incremental
    /// </summary>
    [HttpPost("backup/incremental")]
    public async Task<ActionResult<BackupResult>> CreateIncrementalBackup()
    {
        _logger.LogInformation("User {User} requested incremental backup", User.Identity?.Name);

        var result = await _backupService.CreateIncrementalBackupAsync();
        return Ok(result);
    }

    /// <summary>
    /// Crear backup de transaction log
    /// </summary>
    [HttpPost("backup/log")]
    public async Task<ActionResult<BackupResult>> CreateTransactionLogBackup()
    {
        _logger.LogInformation("User {User} requested transaction log backup", User.Identity?.Name);

        var result = await _backupService.CreateTransactionLogBackupAsync();
        return Ok(result);
    }

    /// <summary>
    /// Listar backups disponibles
    /// </summary>
    [HttpGet("backup/list")]
    public ActionResult<List<BackupInfo>> ListAvailableBackups()
    {
        var backups = _backupService.ListAvailableBackups();
        return Ok(backups);
    }

    /// <summary>
    /// Restaurar desde backup
    /// </summary>
    [HttpPost("backup/restore/{backupFileName}")]
    public async Task<ActionResult<BackupResult>> RestoreFromBackup(string backupFileName)
    {
        _logger.LogWarning("User {User} requested restore from backup: {BackupFile}", 
            User.Identity?.Name, backupFileName);

        var result = await _backupService.RestoreFromBackupAsync(backupFileName);
        return Ok(result);
    }

    /// <summary>
    /// Restaurar a punto en el tiempo
    /// </summary>
    [HttpPost("backup/restore-to-time/{targetTime}")]
    public async Task<ActionResult<BackupResult>> RestoreToPointInTime(DateTime targetTime)
    {
        _logger.LogWarning("User {User} requested point-in-time restore to {TargetTime}", 
            User.Identity?.Name, targetTime);

        var result = await _backupService.RestoreToPointInTimeAsync(targetTime);
        return Ok(result);
    }

    /// <summary>
    /// Verificar integridad de backup
    /// </summary>
    [HttpPost("backup/verify/{backupFileName}")]
    public async Task<ActionResult<bool>> VerifyBackupIntegrity(string backupFileName)
    {
        var result = await _backupService.VerifyBackupIntegrityAsync(backupFileName);
        return Ok(result);
    }

    /// <summary>
    /// Obtener estadísticas de Redis
    /// </summary>
    [HttpGet("cache/statistics")]
    public async Task<ActionResult<RedisStatistics>> GetCacheStatistics()
    {
        var stats = await _redisMonitoringService.GetStatisticsAsync();
        return Ok(stats);
    }

    /// <summary>
    /// Obtener información de fragmentación de memoria
    /// </summary>
    [HttpGet("cache/fragmentation")]
    public async Task<ActionResult<MemoryFragmentationInfo>> GetMemoryFragmentation()
    {
        var info = await _redisMonitoringService.GetMemoryFragmentationAsync();
        return Ok(info);
    }

    /// <summary>
    /// Configurar política de evicción
    /// </summary>
    [HttpPost("cache/eviction-policy/{policy}")]
    public async Task<IActionResult> ConfigureEvictionPolicy(string policy, [FromQuery] long maxMemoryBytes = 536870912)
    {
        if (!Enum.TryParse<EvictionPolicy>(policy, ignoreCase: true, out var evictionPolicy))
            return BadRequest("Invalid eviction policy");

        await _redisMonitoringService.ConfigureEvictionPolicyAsync(evictionPolicy, maxMemoryBytes);
        return Ok(new { message = "Eviction policy configured successfully" });
    }

    /// <summary>
    /// Limpiar keys expiradas
    /// </summary>
    [HttpPost("cache/cleanup-expired")]
    public async Task<IActionResult> CleanupExpiredKeys()
    {
        await _redisMonitoringService.CleanupExpiredKeysAsync();
        return Ok(new { message = "Cleanup completed" });
    }

    /// <summary>
    /// Obtener estado del cluster Elasticsearch
    /// </summary>
    [HttpGet("elasticsearch/health")]
    public async Task<ActionResult<ClusterHealthStatus>> GetElasticsearchHealth()
    {
        var health = await _elasticsearchService.GetClusterHealthAsync();
        return Ok(health);
    }

    /// <summary>
    /// Crear índices avanzados en Elasticsearch
    /// </summary>
    [HttpPost("elasticsearch/create-indices")]
    public async Task<IActionResult> CreateAdvancedIndices()
    {
        _logger.LogInformation("Creating advanced Elasticsearch indices");

        await _elasticsearchService.CreateAdvancedIndicesAsync();
        return Ok(new { message = "Advanced indices created successfully" });
    }

    /// <summary>
    /// Configurar ILM (Index Lifecycle Management)
    /// </summary>
    [HttpPost("elasticsearch/configure-ilm")]
    public async Task<IActionResult> ConfigureILM()
    {
        _logger.LogInformation("Configuring Index Lifecycle Management");

        await _elasticsearchService.ConfigureILMAsync();
        return Ok(new { message = "ILM configured successfully" });
    }

    /// <summary>
    /// Comprimir backups antiguos
    /// </summary>
    [HttpPost("backup/compress/{daysOld}")]
    public async Task<IActionResult> CompressOldBackups(int daysOld = 7)
    {
        _logger.LogInformation("Compressing backups older than {Days} days", daysOld);

        await _backupService.CompressOldBackupsAsync(daysOld);
        return Ok(new { message = "Backup compression completed" });
    }

    /// <summary>
    /// Limpiar backups antiguos
    /// </summary>
    [HttpPost("backup/cleanup/{daysToKeep}")]
    public async Task<IActionResult> CleanupOldBackups(int daysToKeep = 30)
    {
        _logger.LogInformation("Cleaning up backups older than {Days} days", daysToKeep);

        await _backupService.CleanupOldBackupsAsync(daysToKeep);
        return Ok(new { message = "Backup cleanup completed" });
    }

    /// <summary>
    /// Obtener keys de cache por patrón
    /// </summary>
    [HttpGet("cache/keys/{pattern}")]
    public async Task<ActionResult<List<string>>> GetKeysByPattern(string pattern)
    {
        var keys = await _redisMonitoringService.GetKeysByPatternAsync(pattern);
        return Ok(keys);
    }
}
