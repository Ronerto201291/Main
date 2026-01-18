# ?? API Reference - Observability Platform

## ?? Base URL
```
Development:  http://localhost:5000/api
Production:   https://api.observability.platform/api
```

## ?? Authentication
```
Header: Authorization: Bearer {token}
(OAuth2/OIDC ready)
```

---

## ?? LOGS API

### Ingest Log Entry
**POST** `/api/logs/ingest`

**Request Body**:
```json
{
  "level": "Error",
  "message": "Database connection timeout",
  "source": "UserService",
  "properties": {
    "UserId": 123,
    "Operation": "GetUserProfile"
  },
  "exception": "System.Data.CommandTimeoutException: ..."
}
```

**Response** (201 Created):
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "level": "Error",
  "message": "Database connection timeout",
  "timestamp": "2026-01-18T14:30:00Z",
  "source": "UserService"
}
```

**Curl Example**:
```bash
curl -X POST http://localhost:5000/api/logs/ingest \
  -H "Content-Type: application/json" \
  -d '{
    "level": "Error",
    "message": "Sample error",
    "source": "TestApp"
  }'
```

---

### Get Logs (Paginated)
**GET** `/api/logs?page=1&size=50&level=Error&source=UserService&from=2026-01-18&to=2026-01-19`

**Query Parameters**:
| Parameter | Type | Description |
|-----------|------|-------------|
| `page` | int | Page number (1-based) |
| `size` | int | Items per page (default: 50, max: 500) |
| `level` | string | Filter by level: Trace, Debug, Information, Warning, Error, Critical |
| `source` | string | Filter by source/application name |
| `from` | date | Start date (ISO 8601) |
| `to` | date | End date (ISO 8601) |
| `search` | string | Full-text search in message |
| `sortBy` | string | Sort field: timestamp, level (default: -timestamp) |

**Response** (200 OK):
```json
{
  "data": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440000",
      "level": "Error",
      "message": "Database connection timeout",
      "source": "UserService",
      "properties": {
        "UserId": 123,
        "Operation": "GetUserProfile"
      },
      "exception": "...",
      "timestamp": "2026-01-18T14:30:00Z"
    }
  ],
  "pagination": {
    "page": 1,
    "size": 50,
    "total": 1250,
    "totalPages": 25
  }
}
```

**Curl Example**:
```bash
curl http://localhost:5000/api/logs?level=Error&source=UserService&page=1&size=20
```

---

### Search Logs (Full-Text)
**POST** `/api/logs/search`

**Request Body**:
```json
{
  "query": "timeout AND database",
  "filters": {
    "level": ["Error", "Critical"],
    "source": ["UserService", "PaymentService"],
    "from": "2026-01-18T00:00:00Z",
    "to": "2026-01-18T23:59:59Z"
  },
  "pagination": {
    "page": 1,
    "size": 50
  }
}
```

**Response**: Similar a Get Logs

---

### Get Log Entry by ID
**GET** `/api/logs/{id}`

**Response** (200 OK):
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "level": "Error",
  "message": "Database connection timeout",
  "source": "UserService",
  "properties": {
    "UserId": 123,
    "Operation": "GetUserProfile"
  },
  "exception": "System.Data.CommandTimeoutException: ...",
  "timestamp": "2026-01-18T14:30:00Z",
  "environment": "Production"
}
```

---

### Get Logs Statistics
**GET** `/api/logs/stats?from=2026-01-18&to=2026-01-19`

**Response** (200 OK):
```json
{
  "totalCount": 15250,
  "byLevel": {
    "Trace": 2000,
    "Debug": 3000,
    "Information": 5000,
    "Warning": 3000,
    "Error": 1500,
    "Critical": 750
  },
  "bySource": {
    "UserService": 5000,
    "PaymentService": 4000,
    "OrderService": 3250,
    "NotificationService": 3000
  },
  "averageResponseTime": 145,
  "p95ResponseTime": 320,
  "p99ResponseTime": 450
}
```

---

## ?? METRICS API

### Record Metric
**POST** `/api/metrics/record`

**Request Body**:
```json
{
  "name": "api_request_duration_ms",
  "value": 245.5,
  "unit": "milliseconds",
  "tags": {
    "endpoint": "/api/users",
    "method": "GET",
    "status": "200"
  },
  "source": "UserService"
}
```

**Response** (201 Created):
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440001",
  "name": "api_request_duration_ms",
  "value": 245.5,
  "unit": "milliseconds",
  "timestamp": "2026-01-18T14:30:00Z"
}
```

---

### Get Metrics (Time Series)
**GET** `/api/metrics?name=api_request_duration_ms&from=2026-01-18&to=2026-01-19&interval=5m`

**Query Parameters**:
| Parameter | Type | Description |
|-----------|------|-------------|
| `name` | string | Metric name (required) |
| `from` | date | Start date (ISO 8601) |
| `to` | date | End date (ISO 8601) |
| `interval` | string | Aggregation interval: 1m, 5m, 15m, 1h, 1d |
| `aggregation` | string | avg, sum, min, max, count (default: avg) |
| `tags` | string | Filter by tags (e.g., `tags=endpoint:/api/users`) |

**Response** (200 OK):
```json
{
  "metric": "api_request_duration_ms",
  "unit": "milliseconds",
  "dataPoints": [
    {
      "timestamp": "2026-01-18T14:00:00Z",
      "value": 245.5,
      "count": 450
    },
    {
      "timestamp": "2026-01-18T14:05:00Z",
      "value": 238.2,
      "count": 480
    }
  ],
  "aggregation": {
    "avg": 241.8,
    "min": 120.5,
    "max": 890.3,
    "p95": 450.2,
    "p99": 678.5
  }
}
```

---

### Get Metrics Summary
**GET** `/api/metrics/summary?from=2026-01-18&to=2026-01-19`

**Response** (200 OK):
```json
{
  "timeRange": {
    "from": "2026-01-18T00:00:00Z",
    "to": "2026-01-19T00:00:00Z"
  },
  "metrics": [
    {
      "name": "api_request_duration_ms",
      "avg": 241.8,
      "min": 120.5,
      "max": 890.3,
      "p95": 450.2,
      "p99": 678.5,
      "count": 215000
    },
    {
      "name": "db_query_duration_ms",
      "avg": 45.3,
      "min": 5.2,
      "max": 1250.8,
      "p95": 120.5,
      "p99": 250.3,
      "count": 450000
    }
  ],
  "topErrors": [
    {
      "name": "api_errors_total",
      "count": 250,
      "percentChange": 15
    }
  ]
}
```

---

## ?? HEALTH CHECKS API

### Run All Health Checks
**GET** `/api/health-checks/run`

**Response** (200/503):
```json
{
  "status": "Healthy",
  "timestamp": "2026-01-18T14:30:00Z",
  "checks": [
    {
      "name": "database",
      "status": "Healthy",
      "duration": 45,
      "message": "Connection successful"
    },
    {
      "name": "elasticsearch",
      "status": "Degraded",
      "duration": 120,
      "message": "Cluster status: yellow",
      "details": {
        "activeShards": 8,
        "initializingShards": 2,
        "relocatingShards": 0,
        "unassignedShards": 1
      }
    },
    {
      "name": "redis",
      "status": "Healthy",
      "duration": 15,
      "message": "Ping successful"
    }
  ]
}
```

---

### Run Specific Health Check
**GET** `/api/health-checks/run/{serviceName}`

**Response**:
```json
{
  "name": "database",
  "status": "Healthy",
  "timestamp": "2026-01-18T14:30:00Z",
  "duration": 45,
  "message": "Connection successful",
  "details": {
    "connectionString": "postgres:5432",
    "poolSize": 10,
    "activeConnections": 3
  }
}
```

---

### Get Health Checks History
**GET** `/api/health-checks/history?service=database&limit=50`

**Response** (200 OK):
```json
{
  "service": "database",
  "history": [
    {
      "timestamp": "2026-01-18T14:30:00Z",
      "status": "Healthy",
      "duration": 45
    },
    {
      "timestamp": "2026-01-18T14:25:00Z",
      "status": "Healthy",
      "duration": 42
    }
  ],
  "uptime": 99.95,
  "avgDuration": 44
}
```

---

## ?? BACKGROUND JOBS API (Hangfire)

### Get Jobs Status
**GET** `/api/jobs?state=Processing`

**Query Parameters**:
| Parameter | Type | Description |
|-----------|------|-------------|
| `state` | string | Enqueued, Processing, Succeeded, Failed, Deleted |
| `page` | int | Page number |
| `size` | int | Items per page |

**Response** (200 OK):
```json
{
  "data": [
    {
      "id": "123456",
      "type": "CleanupOldLogsJob",
      "state": "Succeeded",
      "createdAt": "2026-01-18T10:00:00Z",
      "startedAt": "2026-01-18T10:00:05Z",
      "completedAt": "2026-01-18T10:05:30Z",
      "result": "Deleted 15000 logs older than 30 days"
    },
    {
      "id": "123457",
      "type": "GenerateDailyReportJob",
      "state": "Processing",
      "createdAt": "2026-01-18T06:00:00Z",
      "startedAt": "2026-01-18T14:30:00Z",
      "progress": 65
    }
  ],
  "pagination": {
    "page": 1,
    "total": 450
  }
}
```

---

### Trigger Manual Job
**POST** `/api/jobs/trigger`

**Request Body**:
```json
{
  "jobType": "CleanupOldLogsJob",
  "parameters": {
    "daysToKeep": 30
  }
}
```

**Response** (202 Accepted):
```json
{
  "jobId": "123458",
  "type": "CleanupOldLogsJob",
  "state": "Enqueued",
  "message": "Job enqueued successfully",
  "statusUrl": "/api/jobs/123458"
}
```

---

### Get Job Details
**GET** `/api/jobs/{jobId}`

**Response** (200 OK):
```json
{
  "id": "123456",
  "type": "CleanupOldLogsJob",
  "state": "Succeeded",
  "createdAt": "2026-01-18T10:00:00Z",
  "startedAt": "2026-01-18T10:00:05Z",
  "completedAt": "2026-01-18T10:05:30Z",
  "duration": 325000,
  "result": "Deleted 15000 logs older than 30 days",
  "logs": [
    "Starting cleanup job...",
    "Found 15000 logs to delete",
    "Deletion completed"
  ]
}
```

---

## ?? DASHBOARD API

### Get Dashboard Summary
**GET** `/api/dashboard/summary?from=2026-01-18&to=2026-01-19`

**Response** (200 OK):
```json
{
  "timeRange": {
    "from": "2026-01-18T00:00:00Z",
    "to": "2026-01-19T00:00:00Z"
  },
  "overview": {
    "totalLogs": 215000,
    "totalMetrics": 450000,
    "totalErrors": 250,
    "systemHealth": "Healthy"
  },
  "topMetrics": [
    {
      "name": "api_request_duration_ms",
      "value": 241.8,
      "trend": -5.2
    }
  ],
  "recentAlerts": [
    {
      "id": "alert-001",
      "title": "High Error Rate",
      "severity": "Critical",
      "timestamp": "2026-01-18T14:00:00Z"
    }
  ]
}
```

---

## ? Error Responses

### Standard Error Format
```json
{
  "error": {
    "code": "INVALID_REQUEST",
    "message": "The request body is invalid",
    "details": [
      {
        "field": "level",
        "message": "The field is required"
      }
    ]
  },
  "timestamp": "2026-01-18T14:30:00Z",
  "traceId": "0HMVPB8G4VE3K:00000001"
}
```

### Common Error Codes
| Code | Status | Description |
|------|--------|-------------|
| `INVALID_REQUEST` | 400 | Request validation failed |
| `UNAUTHORIZED` | 401 | Missing/invalid authorization |
| `FORBIDDEN` | 403 | Insufficient permissions |
| `NOT_FOUND` | 404 | Resource not found |
| `CONFLICT` | 409 | Resource conflict |
| `RATE_LIMITED` | 429 | Too many requests |
| `INTERNAL_ERROR` | 500 | Server error |
| `SERVICE_UNAVAILABLE` | 503 | Service temporarily unavailable |

---

## ?? WebSocket Events (Real-time)

### Connect
```javascript
const socket = io('ws://localhost:5000', {
  transports: ['websocket']
});
```

### Available Events
```javascript
// Listen to new logs
socket.on('log:new', (log) => {
  console.log('New log:', log);
});

// Listen to metric updates
socket.on('metric:updated', (metric) => {
  console.log('Metric updated:', metric);
});

// Listen to health status changes
socket.on('health:changed', (healthStatus) => {
  console.log('Health status changed:', healthStatus);
});

// Listen to job status changes
socket.on('job:status-changed', (job) => {
  console.log('Job status changed:', job);
});
```

---

## ?? Testing with cURL

### Simple Log Ingest
```bash
curl -X POST http://localhost:5000/api/logs/ingest \
  -H "Content-Type: application/json" \
  -d '{
    "level": "Error",
    "message": "Test error message",
    "source": "TestApp",
    "properties": {"key": "value"}
  }'
```

### Get Recent Logs
```bash
curl http://localhost:5000/api/logs?page=1&size=10&level=Error
```

### Check Health
```bash
curl http://localhost:5000/health
```

---

**API Version**: 1.0.0  
**Last Updated**: Enero 2026
