using ServiceMonitorWorker;

var builder = Host.CreateApplicationBuilder(args);

var timeoutSeconds = builder.Configuration.GetValue("MonitorSettings:DefaultTimeoutSeconds", 5);

builder.Services.AddHttpClient("HealthCheckClient", client =>
{
    client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("ServiceMonitorWorker/1.0");
});

builder.Services.AddSingleton<IEndpointRepository, InMemoryEndpointRepository>();
builder.Services.AddSingleton<IEndpointMonitor, EndpointMonitor>();
builder.Services.AddHostedService<MonitorWorkerService>();

var host = builder.Build();
host.Run();
