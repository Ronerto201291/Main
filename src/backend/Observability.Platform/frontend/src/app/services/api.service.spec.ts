import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { ApiService, LogDto, MetricDto, DashboardStats } from './api.service';

describe('ApiService', () => {
  let service: ApiService;
  let httpMock: HttpTestingController;
  const apiUrl = 'http://localhost:5000/api';

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [ApiService]
    });

    service = TestBed.inject(ApiService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should retrieve logs', () => {
    const mockLogs = {
      items: [
        { id: '1', source: 'App', level: 'Info', message: 'Test log', timestamp: new Date().toISOString(), createdAt: new Date().toISOString() }
      ],
      pageNumber: 1,
      pageSize: 50,
      totalCount: 1
    };

    service.getLogs().subscribe(data => {
      expect(data.items.length).toBe(1);
      expect(data.items[0].message).toBe('Test log');
    });

    const req = httpMock.expectOne(`${apiUrl}/logs`);
    expect(req.request.method).toBe('GET');
    req.flush(mockLogs);
  });

  it('should ingest a log', () => {
    const mockLog = {
      source: 'TestApp',
      level: 'Information',
      message: 'Test message'
    };

    service.ingestLog(mockLog).subscribe(logId => {
      expect(logId).toBeTruthy();
    });

    const req = httpMock.expectOne(`${apiUrl}/logs/ingest`);
    expect(req.request.method).toBe('POST');
    req.flush('550e8400-e29b-41d4-a716-446655440000');
  });

  it('should get latest metrics', () => {
    const mockMetrics: MetricDto[] = [
      { id: '1', name: 'cpu_usage', type: 'Gauge', value: 45.5, unit: '%', source: 'server1', timestamp: new Date().toISOString() }
    ];

    service.getLatestMetrics(10).subscribe(metrics => {
      expect(metrics.length).toBe(1);
      expect(metrics[0].name).toBe('cpu_usage');
    });

    const req = httpMock.expectOne(`${apiUrl}/metrics/latest?limit=10`);
    expect(req.request.method).toBe('GET');
    req.flush(mockMetrics);
  });

  it('should get dashboard stats', () => {
    const mockStats: DashboardStats = {
      totalLogs: 1000,
      totalMetrics: 500,
      healthyServices: 5,
      unhealthyServices: 0,
      activeAlerts: 2,
      triggeredAlerts: 1,
      logsByLevel: { 'Information': 800, 'Warning': 150, 'Error': 50 },
      topMetrics: []
    };

    service.getDashboardStats().subscribe(stats => {
      expect(stats.totalLogs).toBe(1000);
      expect(stats.healthyServices).toBe(5);
    });

    const req = httpMock.expectOne(`${apiUrl}/dashboard/stats`);
    expect(req.request.method).toBe('GET');
    req.flush(mockStats);
  });

  it('should get active alerts', () => {
    const mockAlerts = [
      { id: '1', name: 'High CPU', severity: 'Warning', isActive: true, status: 'Triggered', lastTriggeredAt: new Date().toISOString(), triggeredCount: 3 }
    ];

    service.getActiveAlerts().subscribe(alerts => {
      expect(alerts.length).toBe(1);
      expect(alerts[0].name).toBe('High CPU');
    });

    const req = httpMock.expectOne(`${apiUrl}/alerts/active`);
    expect(req.request.method).toBe('GET');
    req.flush(mockAlerts);
  });
});
