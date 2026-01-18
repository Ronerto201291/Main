# Guía de Administración - Observability Platform

## ?? Tabla de Contenidos
1. Backup & Recuperación
2. Monitoreo de Elasticsearch
3. Monitoreo de Redis
4. Recomendaciones de Producción

---

## ?? Backup & Recuperación

### Estrategia de Backup Recomendada

```
Daily Backup Schedule:
??? 02:00 AM - Full Backup (Semanal)
??? 04:00 AM - Incremental Backup (Diario)
??? Cada hora - Transaction Log Backup (Point-in-Time Recovery)
```

### Crear Backups

#### Full Backup
```bash
curl -X POST http://localhost:5000/api/admin/backup/full \
  -H "Authorization: Bearer <admin-token>" \
  -H "Content-Type: application/json"
```

**Respuesta:**
```json
{
  "success": true,
  "backupFileName": "backup-2024-01-15-14-30-00.bak",
  "backupSize": 1073741824,
  "startTime": "2024-01-15T14:30:00Z",
  "endTime": "2024-01-15T14:35:00Z",
  "duration": "00:05:00",
  "message": "Backup completed successfully"
}
```

#### Incremental Backup
```bash
curl -X POST http://localhost:5000/api/admin/backup/incremental \
  -H "Authorization: Bearer <admin-token>"
```

#### Transaction Log Backup (para Point-in-Time Recovery)
```bash
curl -X POST http://localhost:5000/api/admin/backup/log \
  -H "Authorization: Bearer <admin-token>"
```

### Listar Backups Disponibles

```bash
curl -X GET http://localhost:5000/api/admin/backup/list \
  -H "Authorization: Bearer <admin-token>"
```

**Respuesta:**
```json
[
  {
    "fileName": "backup-2024-01-15-14-30-00.bak",
    "filePath": "/backups/backup-2024-01-15-14-30-00.bak",
    "fileSize": 1073741824,
    "createdTime": "2024-01-15T14:30:00Z",
    "backupType": "Full"
  },
  {
    "fileName": "backup-incremental-2024-01-15-16-30-00.bak",
    "fileSize": 52428800,
    "backupType": "Incremental"
  }
]
```

### Restaurar desde Backup

#### Restaurar de un backup completo
```bash
curl -X POST http://localhost:5000/api/admin/backup/restore/backup-2024-01-15-14-30-00.bak \
  -H "Authorization: Bearer <admin-token>"
```

?? **ADVERTENCIA**: La restauración detendrá el servicio temporalmente

#### Restaurar a Punto en el Tiempo
```bash
curl -X POST http://localhost:5000/api/admin/backup/restore-to-time/2024-01-15T14:30:00Z \
  -H "Authorization: Bearer <admin-token>"
```

Esto restaurará:
1. Último backup completo anterior a la fecha
2. Todos los backups incrementales posteriores
3. Logs de transacciones hasta el punto exacto solicitado

### Verificar Integridad de Backup

```bash
curl -X POST http://localhost:5000/api/admin/backup/verify/backup-2024-01-15-14-30-00.bak \
  -H "Authorization: Bearer <admin-token>"
```

**Respuesta:**
```json
{
  "valid": true,
  "backupFileName": "backup-2024-01-15-14-30-00.bak",
  "message": "Backup is valid and can be restored"
}
```

### Mantenimiento de Backups

#### Comprimir Backups Antiguos (> 7 días)
```bash
curl -X POST http://localhost:5000/api/admin/backup/compress/7 \
  -H "Authorization: Bearer <admin-token>"
```

#### Limpiar Backups Muy Antiguos (> 30 días)
```bash
curl -X POST http://localhost:5000/api/admin/backup/cleanup/30 \
  -H "Authorization: Bearer <admin-token>"
```

---

## ?? Monitoreo de Elasticsearch

### Verificar Salud del Cluster

```bash
curl -X GET http://localhost:5000/api/admin/elasticsearch/health \
  -H "Authorization: Bearer <admin-token>"
```

**Respuesta:**
```json
{
  "status": "green",
  "numberOfNodes": 3,
  "numberOfDataNodes": 3,
  "activeShards": 12,
  "activePrimaryShards": 6,
  "relocatingShards": 0,
  "initializingShards": 0,
  "unassignedShards": 0,
  "timestamp": "2024-01-15T14:30:00Z"
}
```

### Estados Posibles:
- **green**: Todos los shards están asignados
- **yellow**: Primary shards están asignados pero replicas no
- **red**: Algunos primary shards no están asignados

### Crear Índices Avanzados

```bash
curl -X POST http://localhost:5000/api/admin/elasticsearch/create-indices \
  -H "Authorization: Bearer <admin-token>"
```

Esto crea:
- Índices de logs con templates
- Índices de métricas con compresión
- Índices de alertas con mappings específicos

### Configurar Index Lifecycle Management (ILM)

```bash
curl -X POST http://localhost:5000/api/admin/elasticsearch/configure-ilm \
  -H "Authorization: Bearer <admin-token>"
```

**Política ILM (Logs):**
- **HOT (0-1 día)**: Rollover o 50GB
- **WARM (1-7 días)**: Shrink a 1 shard
- **COLD (7-20 días)**: Snapshot
- **DELETE (20-30 días)**: Eliminar

---

## ?? Monitoreo de Redis

### Obtener Estadísticas

```bash
curl -X GET http://localhost:5000/api/admin/cache/statistics \
  -H "Authorization: Bearer <admin-token>"
```

**Respuesta:**
```json
{
  "connectedClients": 12,
  "usedMemory": 268435456,
  "usedMemoryPeak": 536870912,
  "totalCommandsProcessed": 1000000,
  "keysCount": 15234,
  "timestamp": "2024-01-15T14:30:00Z"
}
```

### Analizar Fragmentación de Memoria

```bash
curl -X GET http://localhost:5000/api/admin/cache/fragmentation \
  -H "Authorization: Bearer <admin-token>"
```

**Respuesta:**
```json
{
  "usedMemory": 268435456,
  "usedMemoryRss": 318767104,
  "fragmentationRatio": 1.187,
  "isFragmented": false,
  "timestamp": "2024-01-15T14:30:00Z"
}
```

?? Si `fragmentationRatio > 1.5`, considerar hacer `MEMORY DOCTOR`

### Configurar Política de Evicción

```bash
curl -X POST http://localhost:5000/api/admin/cache/eviction-policy/allkeys-lru \
  -H "Authorization: Bearer <admin-token>" \
  -d "maxMemoryBytes=536870912"
```

**Políticas disponibles:**
- `noeviction`: Sin evicción (default)
- `allkeys-lru`: LRU de cualquier key
- `allkeys-lfu`: LFU de cualquier key
- `volatile-lru`: LRU de keys con TTL
- `volatile-lfu`: LFU de keys con TTL
- `volatile-ttl`: Keys con TTL más corto
- `volatile-random`: Keys aleatorias con TTL
- `allkeys-random`: Keys aleatorias

**Recomendado para caché**: `allkeys-lru` con 512MB

### Limpiar Keys Expiradas

```bash
curl -X POST http://localhost:5000/api/admin/cache/cleanup-expired \
  -H "Authorization: Bearer <admin-token>"
```

### Obtener Keys por Patrón

```bash
curl -X GET "http://localhost:5000/api/admin/cache/keys/obs:logs:*" \
  -H "Authorization: Bearer <admin-token>"
```

---

## ?? Recomendaciones para Producción

### Backup Strategy

| Escala | Recomendación |
|--------|---------------|
| Small (< 100GB) | Full Diario + Logs Horario |
| Medium (100GB-1TB) | Full Semanal + Incremental Diario + Logs Horario |
| Large (> 1TB) | Full Mensual + Incremental Semanal + Logs c/4 horas |

### Configuración de Elasticsearch

```
Producción:
- Mínimo 3 nodos
- Replicas: 2 (3 copias totales)
- Shards: 5-10 (según datos)
- ILM habilitado
- Snapshots automáticos
```

### Configuración de Redis

```
Producción:
- Cluster Redis con Sentinel
- Eviction: allkeys-lru
- maxmemory: 80% RAM disponible
- Persistence: AOF (Append Only File)
- Replicación en tiempo real
```

### SQL Server

```
Producción:
- Backup completo: Diario
- Backup transacional: Cada 15-30 min
- Backups en almacenamiento remoto (S3, Azure Blob)
- HA/DR configuration
```

### Monitoreo Continuo

**Métricas a vigilar:**
1. Disk Space (alertar en 80%)
2. Memory Usage (alertar en 90%)
3. CPU (alertar en 80%)
4. Elasticsearch Shard Allocation
5. Redis Memory Fragmentation
6. Backup Success/Failure

---

## ?? Scripts de Mantenimiento

### Script de Backup Automático (Bash)

```bash
#!/bin/bash

# backup-scheduler.sh
TOKEN="<admin-token>"
API_URL="http://localhost:5000/api/admin"

# Full backup cada domingo
if [ "$(date +%A)" == "Sunday" ]; then
    curl -X POST $API_URL/backup/full \
      -H "Authorization: Bearer $TOKEN"
fi

# Incremental backup diario
curl -X POST $API_URL/backup/incremental \
  -H "Authorization: Bearer $TOKEN"

# Comprimir backups > 7 días
curl -X POST $API_URL/backup/compress/7 \
  -H "Authorization: Bearer $TOKEN"

# Limpiar backups > 30 días
curl -X POST $API_URL/backup/cleanup/30 \
  -H "Authorization: Bearer $TOKEN"

# Limpiar cache expirado
curl -X POST $API_URL/cache/cleanup-expired \
  -H "Authorization: Bearer $TOKEN"
```

### Cron Schedule

```bash
# Agregar a crontab
0 2 * * 0 /scripts/backup-scheduler.sh         # Full backup: Domingo 2:00 AM
0 4 * * * /scripts/backup-scheduler.sh         # Incremental: Diario 4:00 AM
0 */4 * * * /scripts/backup-scheduler.sh       # Log backup: Cada 4 horas
```

---

## ?? Troubleshooting

### Elasticsearch Shards Unassigned

```bash
curl -X GET http://localhost:9200/_cat/shards | grep UNASSIGNED
```

**Solución:**
```bash
curl -X PUT http://localhost:9200/_cluster/settings \
  -H "Content-Type: application/json" \
  -d '{
    "transient": {
      "cluster.routing.allocation.enable": "all"
    }
  }'
```

### Redis Memory Fragmentation Alta

```bash
# Dentro de Redis CLI
MEMORY DOCTOR          # Análisis
MEMORY PURGE           # Limpiar fragmentación
```

### Disco Lleno

```bash
# Comprimir y limpiar backups
curl -X POST http://localhost:5000/api/admin/backup/compress/7 \
  -H "Authorization: Bearer <token>"

# Limpiar logs antiguos (en DB)
DELETE FROM Logs WHERE CreatedAt < DATEADD(day, -30, GETDATE())
```

---

**Documentación actualizada: Enero 2024**
