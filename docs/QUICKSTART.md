# ?? Quick Start Guide - Observability Platform

## ? 5 Minutos para tener todo corriendo

### Prerequisitos
- ? Docker & Docker Compose instalados
- ? .NET 10 SDK
- ? Node.js 20+

### Paso 1: Iniciar Stack Completo (1 minuto)

```bash
# Desde la raíz del repositorio
docker-compose up -d

# Esperá a que todos los servicios estén healthy (~30-45 segundos)
docker-compose ps
```

### Paso 2: Migrar Base de Datos (1 minuto)

```bash
cd src/backend/Observability.Platform
dotnet ef database update --project src/Observability.Platform.Api
```

### Paso 3: Iniciar Backend API (1 minuto)

```bash
# Desde C:\Repo_GIT\src\backend\Observability.Platform
dotnet run --project src/Observability.Platform.Api/Observability.Platform.Api.csproj
```

**Esperá a ver**: `Application started. Press Ctrl+C to shut down.`

### Paso 4: Iniciar Frontend (2 minutos - en otra terminal)

```bash
cd src/frontend/observability-dashboard
npm install
npm start
```

### ? ¡Listo!

Abre los servicios en tu navegador:

| Servicio | URL | Usuario/Pass |
|----------|-----|--------------|
| ?? **Dashboard** | http://localhost:80 | - |
| ?? **API** | http://localhost:5000 | - |
| ?? **Kibana** | http://localhost:5601 | - |
| ?? **Elasticsearch** | http://localhost:9200 | - |
| ?? **Hangfire** | http://localhost:5002/hangfire | - |
| ??? **PostgreSQL** | localhost:5432 | observability:observability-password |
| ?? **Redis** | localhost:6379 | password: observability-redis-password |

---

## ?? Probar la API

### Ingestar un Log

```bash
curl -X POST http://localhost:5000/api/logs/ingest \
  -H "Content-Type: application/json" \
  -d '{
    "level": "Error",
    "message": "Sample error from API test",
    "source": "QuickStartTest",
    "properties": {
      "userId": 123,
      "action": "testAction"
    }
  }'
```

### Obtener Logs

```bash
curl "http://localhost:5000/api/logs?page=1&size=10&level=Error"
```

### Health Check

```bash
curl http://localhost:5000/health
```

---

## ?? Registro de Logs desde tu Aplicación

### C# - Usando Serilog

```csharp
using Serilog;

// En tu app
Log.Information("User {UserId} logged in", userId);
Log.Error(ex, "Error processing payment for order {OrderId}", orderId);
```

Automáticamente se enviará a Elasticsearch y aparecerá en el dashboard.

---

## ?? Detener Todo

```bash
# Parar Docker Compose
docker-compose down -v

# O si quieres mantener datos:
docker-compose down
```

---

## ?? Solución de Problemas

### Puerto 5000/5001 ya está en uso

```bash
# Cambiar puerto en docker-compose.yml
# Buscar línea: ports: "5000:5000"
# Cambiar a: ports: "5010:5000"
```

### PostgreSQL no inicia

```bash
# Verificar logs
docker-compose logs postgres

# Limpiar volumen y reintentar
docker volume rm main_postgres_data
docker-compose up postgres -d
```

### Elasticsearch sin datos

```bash
# Esperar a que esté healthy (toma ~30 seg)
docker-compose logs elasticsearch | grep -i "started"

# O verificar estado
curl http://localhost:9200/_cat/health
```

### npm install lento

```bash
# Usar npm ci en lugar de install
npm ci

# O limpiar cache
npm cache clean --force
npm install
```

---

## ?? Siguientes Pasos

1. **Leer documentación**: [docs/ARCHITECTURE.md](../../docs/ARCHITECTURE.md)
2. **Explorar API**: [docs/API.md](../../docs/API.md)
3. **Escribir logs**: Integra Serilog en tu app
4. **Custom dashboards**: Crea tus propias queries en Kibana
5. **Configurar alerts**: Setup de notificaciones

---

## ?? Comandos Útiles

### Backend

```bash
# Build sin ejecutar
dotnet build

# Tests
dotnet test

# Clean
dotnet clean

# Formato de código
dotnet format
```

### Frontend

```bash
# Build para producción
npm run build:prod

# Tests
npm test

# Lint
npm run lint
```

### Docker

```bash
# Ver logs en tiempo real
docker-compose logs -f api

# Ejecutar comando en contenedor
docker-compose exec api dotnet ef database update

# Rebuild image
docker-compose up --build api
```

---

**¿Preguntas?** Revisar [README.md](../../README.md) o [ARCHITECTURE.md](../../docs/ARCHITECTURE.md)
