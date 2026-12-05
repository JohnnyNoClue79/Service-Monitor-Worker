using System.Collections.Concurrent;

namespace ServiceMonitorWorker;

public sealed class MonitorWorkerService(
    IEndpointRepository repository,
    IEndpointMonitor monitor,
    ILogger<MonitorWorkerService> logger) : BackgroundService
{
    private readonly ConcurrentDictionary<string, DateTimeOffset> _nextRunUtc = new();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Service Monitor Worker started at {Time}", DateTimeOffset.UtcNow);

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTimeOffset.UtcNow;
            var dueEndpoints = repository.GetAll()
                .Where(ep => !_nextRunUtc.TryGetValue(ep.Url, out var next) || now >= next)
                .ToList();

            foreach (var endpoint in dueEndpoints)
            {
                _nextRunUtc[endpoint.Url] = now.Add(endpoint.CheckInterval);
                _ = RunCheckAndLogAsync(endpoint, stoppingToken);
            }

            await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
        }
    }

    private async Task RunCheckAndLogAsync(MonitoredEndpoint endpoint, CancellationToken ct)
    {
        var result = await monitor.CheckAsync(endpoint, ct);

        if (result.IsUp)
        {
            logger.LogInformation(
                "[UP]   {Name} ({Url}) -> HTTP {StatusCode} in {ElapsedMs}ms at {Timestamp:u}",
                result.EndpointName,
                result.Url,
                result.StatusCode,
                result.ResponseTimeMs,
                result.CheckedAtUtc);
        }
        else
        {
            logger.LogWarning(
                "[DOWN] {Name} ({Url}) -> Status: {StatusCode} | Latency: {ElapsedMs}ms | Error: {Error} at {Timestamp:u}",
                result.EndpointName,
                result.Url,
                result.StatusCode?.ToString() ?? "N/A",
                result.ResponseTimeMs,
                result.ErrorMessage,
                result.CheckedAtUtc);
        }
    }
}
