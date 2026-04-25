using Hangfire;
using Web.Api.Filters;

namespace Web.Api.Middleware;

/// <summary>
/// Extension methods for configuring middleware in the application pipeline.
/// </summary>
public static class MiddlewareExtensions
{
    /// <summary>
    /// Adds request/response logging middleware to the pipeline.
    /// </summary>
    public static IApplicationBuilder UseRequestResponseLogging(this IApplicationBuilder app)
    {
        app.UseMiddleware<RequestResponseLoggingMiddleware>();

        return app;
    }

    /// <summary>
    /// Adds request timing middleware to the pipeline.
    /// </summary>
    public static IApplicationBuilder UseRequestTiming(this IApplicationBuilder app)
    {
        app.UseMiddleware<RequestTimingMiddleware>();

        return app;
    }

    /// <summary>
    /// Configures Hangfire dashboard if enabled in application settings.
    /// Must be called before API key middleware to allow dashboard access.
    /// </summary>
    public static IApplicationBuilder UseHangfireDashboardIfEnabled(this IApplicationBuilder app)
    {
        IOptions<AppSettings> appSettings = app.ApplicationServices.GetRequiredService<IOptions<AppSettings>>();
        HangfireSettings hangfireSettings = appSettings.Value.Hangfire;
        ILogger<Program> logger = app.ApplicationServices.GetRequiredService<ILogger<Program>>();
        
        logger.LogInformation("Hangfire Enabled: {Enabled}", hangfireSettings.Enabled);
        
        if (hangfireSettings.Enabled)
        {
            try
            {
                logger.LogInformation("Attempting to configure Hangfire dashboard at /job");
                app.UseHangfireDashboard("/job", new DashboardOptions
                {
                    DashboardTitle = "Clean Architecture Jobs",
                    Authorization = new[] { new HangfireAuthorizationFilter(appSettings) }
                });
                logger.LogInformation("Hangfire dashboard configured successfully at /job");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Hangfire dashboard failed to initialize, continuing without it");
            }
        }
        else
        {
            logger.LogWarning("Hangfire is disabled in configuration");
        }
        
        return app;
    }
}
