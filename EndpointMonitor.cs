using System.Diagnostics;

namespace ServiceMonitorWorker;

public interface IEndpointMonitor
{
    Task<HealthCheckResult> CheckAsync(MonitoredEndpoint endpoint, CancellationToken cancellationToken = default);
}

public sealed class EndpointMonitor(IHttpClientFactory httpClientFactory) : IEndpointMonitor
{
    public async Task<HealthCheckResult> CheckAsync(
        MonitoredEndpoint endpoint,
        CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient("HealthCheckClient");
        var sw = Stopwatch.StartNew();
        var checkedAt = DateTimeOffset.UtcNow;

        try
        {
            using var response = await client.GetAsync(endpoint.Url, cancellationToken);
            sw.Stop();

            var statusCode = (int)response.StatusCode;
            var isUp = response.IsSuccessStatusCode;

            return new HealthCheckResult(
                EndpointName: endpoint.Name,
                Url: endpoint.Url,
                IsUp: isUp,
                StatusCode: statusCode,
                ResponseTimeMs: sw.ElapsedMilliseconds,
                CheckedAtUtc: checkedAt,
                ErrorMessage: isUp ? null : $"Non-success HTTP status: {statusCode} ({response.ReasonPhrase})"
            );
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            sw.Stop();
            return new HealthCheckResult(
                EndpointName: endpoint.Name,
                Url: endpoint.Url,
                IsUp: false,
                StatusCode: null,
                ResponseTimeMs: sw.ElapsedMilliseconds,
                CheckedAtUtc: checkedAt,
                ErrorMessage: "Request timed out"
            );
        }
        catch (HttpRequestException ex)
        {
            sw.Stop();
            return new HealthCheckResult(
                EndpointName: endpoint.Name,
                Url: endpoint.Url,
                IsUp: false,
                StatusCode: null,
                ResponseTimeMs: sw.ElapsedMilliseconds,
                CheckedAtUtc: checkedAt,
                ErrorMessage: ex.Message
            );
        }
    }
}
