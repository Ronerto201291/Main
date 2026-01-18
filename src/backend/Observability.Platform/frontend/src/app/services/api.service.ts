import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface LogDto {
  id: string;
  source: string;
  level: string;
  message: string;
  timestamp: string;
  createdAt: string;
}

export interface MetricDto {
  id: string;
  name: string;
  type: string;
  value: number;
  unit: string;
  source: string;
  timestamp: string;
}

export interface HealthCheckDto {
  id: string;
  serviceName: string;
  endpoint: string;
  status: string;
  responseTimeMs?: number;
  lastCheckTime: string;
  consecutiveFailures: number;
}

export interface AlertDto {
  id: string;
  name: string;
  description: string;
  severity: string;
  isActive: boolean;
  status: string;
  lastTriggeredAt?: string;
  triggeredCount: number;
}

export interface DashboardStats {
  totalLogs: number;
  totalMetrics: number;
  healthyServices: number;
  unhealthyServices: number;
  activeAlerts: number;
  triggeredAlerts: number;
  logsByLevel: { [key: string]: number };
  topMetrics: MetricSummary[];
}

export interface MetricSummary {
  name: string;
  value: number;
  lastUpdated: string;
}

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private apiUrl = 'http://localhost:5000/api';

  constructor(private http: HttpClient) { }

  // Logs
  getLogs(pageNumber: number = 1, pageSize: number = 50): Observable<any> {
    return this.http.get(`${this.apiUrl}/logs`, {
      params: { pageNumber: pageNumber.toString(), pageSize: pageSize.toString() }
    });
  }

  searchLogs(searchTerm: string, level?: string, source?: string): Observable<any> {
    return this.http.get(`${this.apiUrl}/logs/search`, {
      params: {
        searchTerm: searchTerm || '',
        level: level || '',
        source: source || ''
      }
    });
  }

  ingestLog(log: any): Observable<string> {
    return this.http.post<string>(`${this.apiUrl}/logs/ingest`, log);
  }

  // Metrics
  getMetrics(pageNumber: number = 1, pageSize: number = 50): Observable<any> {
    return this.http.get(`${this.apiUrl}/metrics`, {
      params: { pageNumber: pageNumber.toString(), pageSize: pageSize.toString() }
    });
  }

  getLatestMetrics(limit: number = 10): Observable<MetricDto[]> {
    return this.http.get<MetricDto[]>(`${this.apiUrl}/metrics/latest`, {
      params: { limit: limit.toString() }
    });
  }

  ingestMetric(metric: any): Observable<string> {
    return this.http.post<string>(`${this.apiUrl}/metrics/ingest`, metric);
  }

  // Health Checks
  getAllHealthChecks(): Observable<HealthCheckDto[]> {
    return this.http.get<HealthCheckDto[]>(`${this.apiUrl}/healthchecks`);
  }

  getUnhealthyServices(): Observable<HealthCheckDto[]> {
    return this.http.get<HealthCheckDto[]>(`${this.apiUrl}/healthchecks/unhealthy`);
  }

  executeHealthChecks(): Observable<any> {
    return this.http.post(`${this.apiUrl}/healthchecks/execute`, {});
  }

  // Alerts
  getActiveAlerts(): Observable<AlertDto[]> {
    return this.http.get<AlertDto[]>(`${this.apiUrl}/alerts/active`);
  }

  getTriggeredAlerts(): Observable<AlertDto[]> {
    return this.http.get<AlertDto[]>(`${this.apiUrl}/alerts/triggered`);
  }

  createAlert(alert: any): Observable<string> {
    return this.http.post<string>(`${this.apiUrl}/alerts`, alert);
  }

  acknowledgeAlert(alertId: string, acknowledgedBy: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/alerts/${alertId}/acknowledge`, { acknowledgedBy });
  }

  resolveAlert(alertId: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/alerts/${alertId}/resolve`, {});
  }

  // Dashboard
  getDashboardStats(): Observable<DashboardStats> {
    return this.http.get<DashboardStats>(`${this.apiUrl}/dashboard/stats`);
  }

  getLogStats(): Observable<{ [key: string]: number }> {
    return this.http.get<{ [key: string]: number }>(`${this.apiUrl}/dashboard/log-stats`);
  }
}
