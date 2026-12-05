namespace ServiceMonitorWorker;

public sealed record MonitoredEndpoint(
    string Name,
    string Url,
    TimeSpan CheckInterval
);

public sealed record HealthCheckResult(
    string EndpointName,
    string Url,
    bool IsUp,
    int? StatusCode,
    long ResponseTimeMs,
    DateTimeOffset CheckedAtUtc,
    string? ErrorMessage = null
);

public interface IEndpointRepository
{
    IReadOnlyList<MonitoredEndpoint> GetAll();
    void Add(MonitoredEndpoint endpoint);
}

public sealed class InMemoryEndpointRepository : IEndpointRepository
{
    private readonly List<MonitoredEndpoint> _endpoints =
    [
        new("AuthApi-Health", "https://httpstat.us/200", TimeSpan.FromSeconds(10)),
        new("Gateway-Status", "https://httpstat.us/503", TimeSpan.FromSeconds(15)),
        new("Public-DNS-Check", "https://www.google.com", TimeSpan.FromSeconds(20))
    ];

    public IReadOnlyList<MonitoredEndpoint> GetAll() => _endpoints.AsReadOnly();

    public void Add(MonitoredEndpoint endpoint)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        _endpoints.Add(endpoint);
    }
}
