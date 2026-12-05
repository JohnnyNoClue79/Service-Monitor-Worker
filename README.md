# Service Monitor Worker (.NET 8)

A .NET 8 Worker Service that periodically checks the health of configured URLs on independent intervals and logs whether each service is up or down. Built with `BackgroundService`, `IHttpClientFactory`, and Dependency Injection, and structured for straightforward extension to database persistence and alerting.

## Features
- **Independent Check Intervals:** Polls multiple configured endpoints on per-service schedules without blocking the main worker loop.
- **Structured Health Telemetry:** Captures up/down status, HTTP status code, response latency (ms), UTC timestamp, and timeout/network error details.
- **Centralized Logging:** Outputs clear `[UP]` and `[DOWN]` diagnostics via `Microsoft.Extensions.Logging`.
- **Clean Repository Pattern:** Separates endpoint configuration (`IEndpointRepository`) from HTTP probe logic (`IEndpointMonitor`) for easy database or config-file extension.

## Tech Stack
- .NET 8 Worker Service (`BackgroundService`, Generic Host)
- `IHttpClientFactory` / `HttpClient` for resilient HTTP health checks
- Built-in Dependency Injection (`Microsoft.Extensions.DependencyInjection`)

## Project Structure
```text
Service-Monitor-Worker/
├── Program.cs                  # Configures Generic Host, HttpClient, DI, and hosted worker
├── Endpoints.cs                # MonitoredEndpoint / HealthCheckResult models and repository
├── EndpointMonitor.cs          # Executes HTTP probes and handles timeouts/exceptions
├── MonitorWorkerService.cs     # BackgroundService scheduler loop and structured logging
├── appsettings.json            # Logging and timeout settings
└── ServiceMonitorWorker.csproj # .NET 8 project file
```

## Quick Start

1. **Clone the repository**
   ```bash
   git clone https://github.com/JohnnyNoClue79/Service-Monitor-Worker.git
   cd Service-Monitor-Worker
   ```

2. **Restore dependencies and run**
   ```bash
   dotnet restore
   dotnet run
   ```

## Sample Output
```text
info: ServiceMonitorWorker.MonitorWorkerService[0]
      Service Monitor Worker started at 2026-12-04 20:00:00 +00:00
info: ServiceMonitorWorker.MonitorWorkerService[0]
      [UP]   AuthApi-Health (https://httpstat.us/200) -> HTTP 200 in 142ms at 2026-12-04 20:00:00Z
warn: ServiceMonitorWorker.MonitorWorkerService[0]
      [DOWN] Gateway-Status (https://httpstat.us/503) -> Status: 503 | Latency: 118ms | Error: Non-success HTTP status: 503 (Service Unavailable) at 2026-12-04 20:00:00Z
```
