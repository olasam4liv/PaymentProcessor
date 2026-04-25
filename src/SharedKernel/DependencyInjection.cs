using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Extensions.Http;
using SharedKernel.Helper;
using SharedKernel.Helper.Interfaces;
using SharedKernel.Utilities;
using SharedKernel.Utilities.Interfaces;

namespace SharedKernel;

public static class SharedKernelServiceCollectionExtensions
{
    private static readonly Action<ILogger, int, double, System.Net.HttpStatusCode, Exception?> LogRetry =
        LoggerMessage.Define<int, double, System.Net.HttpStatusCode>(LogLevel.Warning,
            new EventId(1, nameof(LogRetry)),
            "Retry {RetryCount} after {Delay}s due to {StatusCode}");

    private static readonly Action<ILogger, double, System.Net.HttpStatusCode, Exception?> LogCircuitOpen =
        LoggerMessage.Define<double, System.Net.HttpStatusCode>(LogLevel.Warning,
            new EventId(2, nameof(LogCircuitOpen)),
            "Circuit opened for {BreakDelay}s due to {StatusCode}");

    private static readonly Action<ILogger, Exception?> LogCircuitReset =
        LoggerMessage.Define(LogLevel.Information,
            new EventId(3, nameof(LogCircuitReset)),
            "Circuit reset");

    private static readonly Action<ILogger, Exception?> LogCircuitHalfOpen =
        LoggerMessage.Define(LogLevel.Information,
            new EventId(4, nameof(LogCircuitHalfOpen)),
            "Circuit half-open: trial call allowed");

    public static IServiceCollection AddSharedKernel(this IServiceCollection services)
    {   
        services.AddSingleton(sp =>
        {
            return new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {
                PropertyNameCaseInsensitive = true
            };
        });
        services.AddSingleton<ISerializerService, SerializerService>();
        services.AddScoped<IHttpClientHelper, HttpClientHelper>();

        // Named client with resilience policies
       services.AddHttpClient("HttpClientHelper")
                .AddPolicyHandler((sp, _) => GetRetryPolicy(sp.GetRequiredService<ILoggerFactory>().CreateLogger("HttpClientResilience")))
                .AddPolicyHandler((sp, _) => GetCircuitBreakerPolicy(sp.GetRequiredService<ILoggerFactory>().CreateLogger("HttpClientResilience")));

        return services;
    }

    private static Polly.Retry.AsyncRetryPolicy<HttpResponseMessage> GetRetryPolicy(ILogger logger)
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryCount, _) =>
                {
                    LogRetry(logger,
                        retryCount,
                        timespan.TotalSeconds,
                        outcome.Result?.StatusCode ?? System.Net.HttpStatusCode.InternalServerError,
                        null);
                });
    }

    private static Polly.CircuitBreaker.AsyncCircuitBreakerPolicy<HttpResponseMessage> GetCircuitBreakerPolicy(ILogger logger)
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromSeconds(30),
                onBreak: (outcome, breakDelay) =>
                {
                    LogCircuitOpen(logger,
                        breakDelay.TotalSeconds,
                        outcome.Result?.StatusCode ?? System.Net.HttpStatusCode.InternalServerError,
                        null);
                },
                onReset: () =>
                {
                    LogCircuitReset(logger, null);
                },
                onHalfOpen: () =>
                {
                    LogCircuitHalfOpen(logger, null);
                });
    }
}

