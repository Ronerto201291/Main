-- Create extensions
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- Create Hangfire schema and tables
CREATE SCHEMA IF NOT EXISTS hangfire;

-- Hangfire Job Storage
CREATE TABLE IF NOT EXISTS hangfire.job (
    id BIGSERIAL PRIMARY KEY,
    state_id BIGINT,
    state_name VARCHAR(20),
    invocation_data TEXT NOT NULL,
    arguments TEXT NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    expire_at TIMESTAMP
);

CREATE TABLE IF NOT EXISTS hangfire.state (
    id BIGSERIAL PRIMARY KEY,
    job_id BIGINT NOT NULL REFERENCES hangfire.job(id),
    name VARCHAR(20) NOT NULL,
    reason VARCHAR(100),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    data TEXT
);

CREATE TABLE IF NOT EXISTS hangfire.jobqueue (
    id BIGSERIAL PRIMARY KEY,
    job_id BIGINT NOT NULL REFERENCES hangfire.job(id),
    queue VARCHAR(50) NOT NULL,
    fetched_at TIMESTAMP
);

CREATE TABLE IF NOT EXISTS hangfire.counter (
    id BIGSERIAL PRIMARY KEY,
    key VARCHAR(100) NOT NULL,
    value INT NOT NULL,
    expire_at TIMESTAMP
);

CREATE TABLE IF NOT EXISTS hangfire.hash (
    id BIGSERIAL PRIMARY KEY,
    key VARCHAR(100) NOT NULL,
    field VARCHAR(100) NOT NULL,
    value TEXT,
    expire_at TIMESTAMP
);

CREATE TABLE IF NOT EXISTS hangfire.list (
    id BIGSERIAL PRIMARY KEY,
    key VARCHAR(100) NOT NULL,
    value TEXT,
    expire_at TIMESTAMP
);

CREATE TABLE IF NOT EXISTS hangfire.set (
    id BIGSERIAL PRIMARY KEY,
    key VARCHAR(100) NOT NULL,
    value VARCHAR(100) NOT NULL,
    score FLOAT NOT NULL DEFAULT 0,
    expire_at TIMESTAMP
);

-- Create indexes for performance
CREATE INDEX IF NOT EXISTS idx_job_state_id ON hangfire.job(state_id);
CREATE INDEX IF NOT EXISTS idx_state_job_id ON hangfire.state(job_id);
CREATE INDEX IF NOT EXISTS idx_jobqueue_job_id ON hangfire.jobqueue(job_id);
CREATE INDEX IF NOT EXISTS idx_jobqueue_queue ON hangfire.jobqueue(queue);
CREATE INDEX IF NOT EXISTS idx_counter_key ON hangfire.counter(key);
CREATE INDEX IF NOT EXISTS idx_hash_key ON hangfire.hash(key);
CREATE INDEX IF NOT EXISTS idx_list_key ON hangfire.list(key);
CREATE INDEX IF NOT EXISTS idx_set_key ON hangfire.set(key);

-- Create application schema
CREATE SCHEMA IF NOT EXISTS public;

-- Logs table
CREATE TABLE IF NOT EXISTS public.logs (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    level VARCHAR(20) NOT NULL,
    message TEXT NOT NULL,
    properties JSONB,
    exception TEXT,
    timestamp TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    source VARCHAR(255),
    environment VARCHAR(50)
);

-- Metrics table
CREATE TABLE IF NOT EXISTS public.metrics (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    name VARCHAR(255) NOT NULL,
    value NUMERIC NOT NULL,
    unit VARCHAR(50),
    tags JSONB,
    timestamp TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    source VARCHAR(255)
);

-- Health Checks table
CREATE TABLE IF NOT EXISTS public.health_checks (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    service_name VARCHAR(255) NOT NULL,
    status VARCHAR(20) NOT NULL,
    message TEXT,
    details JSONB,
    duration_ms INT,
    checked_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Create indexes
CREATE INDEX IF NOT EXISTS idx_logs_timestamp ON public.logs(timestamp DESC);
CREATE INDEX IF NOT EXISTS idx_logs_level ON public.logs(level);
CREATE INDEX IF NOT EXISTS idx_logs_source ON public.logs(source);
CREATE INDEX IF NOT EXISTS idx_metrics_timestamp ON public.metrics(timestamp DESC);
CREATE INDEX IF NOT EXISTS idx_metrics_name ON public.metrics(name);
CREATE INDEX IF NOT EXISTS idx_health_timestamp ON public.health_checks(checked_at DESC);
CREATE INDEX IF NOT EXISTS idx_health_service ON public.health_checks(service_name);

-- Grant permissions to application user
GRANT USAGE ON SCHEMA hangfire TO observability;
GRANT CREATE ON SCHEMA hangfire TO observability;
GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA hangfire TO observability;
GRANT ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA hangfire TO observability;

GRANT USAGE ON SCHEMA public TO observability;
GRANT CREATE ON SCHEMA public TO observability;
GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA public TO observability;
GRANT ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA public TO observability;
