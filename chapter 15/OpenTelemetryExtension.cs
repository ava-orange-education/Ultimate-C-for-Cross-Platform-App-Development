using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace Chapter15;

public static class OpenTelemetryExtension
{
    public static void AddOpenTelemetryServices(this IServiceCollection services, IConfiguration configuration)
    {
        var serviceName = configuration["DistributedTracing:Jaeger:ServiceName"] ?? "Chapter15";
        var jaegerHost = configuration["DistributedTracing:Jaeger:Host"] ?? "localhost";
        var jaegerPort = int.Parse(configuration["DistributedTracing:Jaeger:Port"] ?? "6831");

        services.AddOpenTelemetry()
            .ConfigureResource(resource => resource
                .AddService(serviceName))
            .WithTracing(tracing => tracing
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddOtlpExporter(options =>
                {
                    options.Endpoint = new Uri($"http://{jaegerHost}:4317");
                }));
    }
}