using Microsoft.AspNetCore.Diagnostics;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.DataContracts;

namespace Web.Api.Infrastructure;

internal sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IHostEnvironment environment,
    TelemetryClient telemetryClient)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {

        logger.LogError(exception, "Unhandled exception occurred");

        // Log to Application Insights
        var exceptionTelemetry = new ExceptionTelemetry(exception)
        {
            SeverityLevel = SeverityLevel.Error,
            Timestamp = DateTimeOffset.UtcNow
        };
        exceptionTelemetry.Properties.Add("Path", httpContext.Request.Path);
        exceptionTelemetry.Properties.Add("Method", httpContext.Request.Method);
        exceptionTelemetry.Properties.Add("QueryString", httpContext.Request.QueryString.ToString());
        exceptionTelemetry.Properties.Add("UserAgent", httpContext.Request.Headers["User-Agent"].ToString());
        telemetryClient.TrackException(exceptionTelemetry);

        if (httpContext.Response.HasStarted)
        {
            logger.LogWarning("Response has already started, global exception handler cannot write error response");
            return false;
        }

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        var problem = Result.Failure(
            message: environment.IsDevelopment() ? exception.Message : "An unexpected error occurred",
            responseCode: ResponseStatusCode.InternalServerError.ResponseCode);

        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);

        return true;
    }
}
