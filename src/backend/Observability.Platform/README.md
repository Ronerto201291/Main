# Observability Platform

Una plataforma integral de observabilidad tipo Datadog, construida con **.NET 10**, **Angular 17** y **Elasticsearch**, que unifica en un solo panel:
- **Logs centralizados** (Elasticsearch)
- **Métricas en tiempo real** (Prometheus-style)
- **Health Checks** de APIs (.NET)
- **Sistema de Alertas** inteligente
- **Dashboard** completo en tiempo real

## ??? Arquitectura

### Backend (.NET)
- **DDD (Domain-Driven Design)** con agregados, entidades y value objects
- **CQRS** (Command Query Responsibility Segregation) con MediatR
- **Clean Architecture** en 4 capas:
  - Domain Layer
  - Application Layer
  - Infrastructure Layer
  - API Layer

### Frontend (Angular)
- **Material Design** UI
- **Autenticación JWT** con roles (Admin, Operator, Viewer)
- **Guards de rutas** protegidas
- **Servicios HTTP** con interceptores JWT
- **Componentes reutilizables**

### Infraestructura
- **SQL Server** para datos estructurados
- **Elasticsearch** para logs y búsqueda
- **Redis** para caché distribuido
- **Hangfire** para background jobs
- **Docker & Docker Compose** para desarrollo local
- **CloudFormation** para AWS

## ?? Quick Start

### Opción 1: Docker Compose (Recomendado)

```bash
# Clonar repositorio
git clone <repo-url>
cd observability-platform

# Iniciar stack completo
docker-compose up -d

# Esperar 30 segundos a que todos los servicios se inicialicen

# Acceder a la aplicación
Frontend:  http://localhost:4200
API:       http://localhost:5000
Swagger:   http://localhost:5000/swagger
Hangfire:  http://localhost:5000/hangfire
Kibana:    http://localhost:5601
```

### Opción 2: Desarrollo Local

#### Prerequisitos
- .NET 10 SDK
- Node.js 20+
- SQL Server 2022
- Elasticsearch 8.10+
- Redis 7+

#### Backend
```bash
cd src/Observability.Platform.Api

# Restaurar dependencias
dotnet restore

# Aplicar migraciones
dotnet ef database update

# Ejecutar API
dotnet run

# Tests
dotnet test
```

#### Frontend
```bash
cd frontend

# Instalar dependencias
npm install

# Desarrollo
ng serve

# Build producción
ng build --configuration production
```

## ?? Autenticación

### Usuarios de Demo
- **Admin**: `admin` / `admin123`
- **Operator**: `operator` / `operator123`
- **Viewer**: `viewer` / `viewer123`

### JWT Token
Los tokens tienen una duración de 24 horas configurables en `appsettings.json`

## ?? Características

### Logs
- Ingestión masiva de logs (batch)
- Búsqueda avanzada con filtros
- Integración con Elasticsearch para full-text search
- Retención configurable (default: 30 días)

### Métricas
- Tipos soportados: Gauge, Counter, Histogram, Summary
- Tags personalizadas
- Agregación automática
- Retención configurable (default: 90 días)

### Health Checks
- Monitoreo automático cada 5 minutos
- Detección de servicios no saludables
- Historial de cambios de estado
- Alertas en cascada

### Alertas
- Creación de reglas personalizadas
- Operadores: GreaterThan, LessThan, Equals, NotEquals
- Notificaciones multi-canal:
  - Email
  - Slack
  - Microsoft Teams
  - Webhooks personalizados
- Estados: Healthy, Triggered, Acknowledged, Resolved
- Supresión temporal de alertas

### Dashboard
- Estadísticas en tiempo real
- Gráficos de métricas
- Estado de servicios
- Contador de alertas

## ??? Background Jobs (Hangfire)

Ejecutados automáticamente:

| Job | Frecuencia | Descripción |
|-----|-----------|-------------|
| execute-health-checks | Cada 5 min | Verifica salud de todos los servicios |
| evaluate-alerts | Cada 1 min | Evalúa reglas de alertas activas |
| cleanup-old-logs | Diario 2:00 AM | Elimina logs más antiguos que 30 días |
| aggregate-metrics | Cada 5 min | Agrega métricas en intervalos |

Acceso: http://localhost:5000/hangfire (requiere autenticación)

## ?? Endpoint API

### Logs
```bash
POST   /api/logs/ingest              # Ingestar un log
POST   /api/logs/ingest-batch        # Ingestar lotes de logs
GET    /api/logs/{id}                # Obtener log por ID
GET    /api/logs/source/{source}     # Obtener logs por fuente
GET    /api/logs/level/{level}       # Obtener logs por nivel
GET    /api/logs/search              # Búsqueda avanzada
```

### Métricas
```bash
POST   /api/metrics/ingest           # Ingestar métrica
POST   /api/metrics/ingest-batch     # Ingestar lotes
GET    /api/metrics/{id}             # Obtener métrica por ID
GET    /api/metrics/name/{name}      # Obtener por nombre
GET    /api/metrics/latest           # Últimas métricas
```

### Health Checks
```bash
POST   /api/healthchecks             # Crear health check
GET    /api/healthchecks/{id}        # Obtener por ID
GET    /api/healthchecks             # Obtener todos
GET    /api/healthchecks/unhealthy   # Obtener no saludables
POST   /api/healthchecks/execute     # Ejecutar checks
POST   /api/healthchecks/{id}/report # Reportar estado
```

### Alertas
```bash
POST   /api/alerts                   # Crear alerta
GET    /api/alerts/{id}              # Obtener por ID
GET    /api/alerts/active            # Obtener activas
GET    /api/alerts/triggered         # Obtener disparadas
GET    /api/alerts/severity/{sev}    # Obtener por severidad
POST   /api/alerts/{id}/trigger      # Disparar alerta
POST   /api/alerts/{id}/acknowledge  # Reconocer alerta
POST   /api/alerts/{id}/resolve      # Resolver alerta
POST   /api/alerts/evaluate          # Evaluar todas
```

### Dashboard
```bash
GET    /api/dashboard/stats          # Estadísticas generales
GET    /api/dashboard/log-stats      # Estadísticas de logs
```

### Autenticación
```bash
POST   /api/auth/login               # Login con usuario/contraseña
POST   /api/auth/validate            # Validar token
POST   /api/auth/api-key             # Generar API key
```

## ?? Deploying en AWS

### Con CloudFormation
```bash
aws cloudformation create-stack \
  --stack-name observability-platform \
  --template-body file://infrastructure/cloudformation-template.json \
  --parameters \
    ParameterKey=EnvironmentName,ParameterValue=production \
    ParameterKey=ContainerImage,ParameterValue=<ECR-URI>:latest \
  --capabilities CAPABILITY_NAMED_IAM
```

### Con ECS
```bash
# Push de imagen a ECR
aws ecr get-login-password --region us-east-1 | docker login --username AWS --password-stdin <ECR-URL>
docker tag observability-api:latest <ECR-URL>/observability-api:latest
docker push <ECR-URL>/observability-api:latest

# Actualizar servicio ECS
aws ecs update-service --cluster observability-cluster --service observability-service --force-new-deployment
```

## ?? Ejemplo de Uso

### Ingestar Logs
```bash
curl -X POST http://localhost:5000/api/logs/ingest \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "source": "MyApp",
    "level": "Error",
    "message": "Database connection failed",
    "exception": "SqlException: Connection timeout",
    "tags": {
      "service": "database",
      "environment": "production"
    }
  }'
```

### Ingestar Métricas
```bash
curl -X POST http://localhost:5000/api/metrics/ingest \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "cpu_usage",
    "type": "Gauge",
    "value": 78.5,
    "unit": "%",
    "source": "server-1",
    "tags": {
      "region": "us-east-1",
      "instance": "prod-api-01"
    }
  }'
```

### Crear Alerta
```bash
curl -X POST http://localhost:5000/api/alerts \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "High CPU Usage",
    "description": "Alert when CPU exceeds 80%",
    "severity": "Warning",
    "metricName": "cpu_usage",
    "operator": "GreaterThan",
    "threshold": 80.0,
    "evaluationIntervalSeconds": 60,
    "datapointsToAlarm": 2,
    "emailNotification": true,
    "slackNotification": true,
    "webhookUrl": "https://hooks.slack.com/services/YOUR/WEBHOOK"
  }'
```

## ?? Testing

### Unit Tests
```bash
cd src/Observability.Platform.Tests
dotnet test
```

### Tests Angular
```bash
cd frontend
npm test
```

### Integration Tests
```bash
dotnet test --configuration Release
```

## ?? Monitoreo & Logs

- **Swagger/OpenAPI**: http://localhost:5000/swagger
- **Hangfire Dashboard**: http://localhost:5000/hangfire
- **Kibana**: http://localhost:5601 (para Elasticsearch)
- **Health Checks**: http://localhost:5000/health
- **API Logs**: SQL Server (base de datos `observability-logs`)

## ?? Configuración

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=ObservabilityPlatform;..."
  },
  "Elasticsearch": {
    "Uri": "http://localhost:9200",
    "IndexPrefix": "observability"
  },
  "Redis": {
    "Connection": "localhost:6379"
  },
  "JwtSettings": {
    "Secret": "your-secret-key",
    "ExpirationHours": 24
  },
  "DataRetention": {
    "LogsRetentionDays": 30,
    "MetricsRetentionDays": 90,
    "HealthCheckRetentionDays": 60
  }
}
```

## ?? Documentación Adicional

- [DDD Architecture](docs/architecture-ddd.md)
- [CQRS Pattern](docs/architecture-cqrs.md)
- [API Reference](docs/api-reference.md)
- [Deployment Guide](docs/deployment.md)
- [Contributing](CONTRIBUTING.md)

## ?? Licencia

MIT License - Ver LICENSE file

## ?? Contribuciones

Las contribuciones son bienvenidas. Por favor:

1. Fork el proyecto
2. Crea una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## ?? Soporte

Para reportar issues o solicitar features, abre un issue en GitHub.

---

**Construido con ?? usando .NET 10 + Angular 17**
