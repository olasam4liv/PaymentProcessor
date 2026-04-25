using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.DataContracts;
using Microsoft.IO;

namespace Web.Api.Middleware;

/// <summary>
/// Middleware to log detailed information about incoming HTTP requests and outgoing HTTP responses. It captures the request method, URL, headers, and body (with a configurable size limit) for incoming requests, as well as the response status code, headers, and body for outgoing responses. The middleware also tracks the time taken to process each request and logs this information using Serilog. Additionally, it integrates with Application Insights to track request telemetry and exceptions, providing comprehensive monitoring and diagnostics for the application.
/// The middleware ensures that sensitive information in headers is redacted and that large request/response bodies are truncated in the logs to prevent performance issues and excessive log sizes. It also uses correlation IDs to link request and response logs together, making it easier to trace the flow of requests through the system.    
/// </summary>
public class RequestResponseLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly Serilog.ILogger _logger;
    private readonly TelemetryClient _telemetryClient;
    private readonly RecyclableMemoryStreamManager _recyclableMemoryStreamManager;
    private const int MaxBodyLogSize = 4096; // 4KB limit for body logging
    
    /// <summary>
    /// Initializes a new instance of the <see cref="RequestResponseLoggingMiddleware"/> class with the specified dependencies. The constructor takes a RequestDelegate for the next middleware in the pipeline, a Serilog logger for logging request and response information, and an Application Insights TelemetryClient for tracking request telemetry and exceptions. It also initializes a RecyclableMemoryStreamManager to efficiently manage memory streams used for capturing request and response bodies.
    /// </summary>
    /// <param name="next">The next middleware in the pipeline.</param>
    /// <param name="logger">The Serilog logger instance.</param>
    /// <param name="telemetryClient">The Application Insights telemetry client.</param>
    public RequestResponseLoggingMiddleware(RequestDelegate next, Serilog.ILogger logger, TelemetryClient telemetryClient)
    {
        _next = next;
        _logger = logger;
        _telemetryClient = telemetryClient;
        _recyclableMemoryStreamManager = new RecyclableMemoryStreamManager();
    }

    /// <summary>
    /// Invokes the middleware to log request and response information for the given HTTP context.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <returns>A task that represents the completion of request processing.</returns>

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestId = Guid.NewGuid();

        // Add correlation ID and contextual information to all logs in this request scope
        using (LogContext.PushProperty("RequestId", requestId))
        using (LogContext.PushProperty("ClientIP", context.Connection.RemoteIpAddress?.ToString()))
        using (LogContext.PushProperty("UserAgent", context.Request.Headers["User-Agent"].ToString()))
        using (LogContext.PushProperty("CorrelationId", context.TraceIdentifier))
        {
            await LogRequest(context, requestId.ToString());

            // Capture response
            Stream originalBodyStream = context.Response.Body;
            await using Stream responseBody = _recyclableMemoryStreamManager.GetStream();
            context.Response.Body = responseBody;

            try
            {
                await _next(context);
                stopwatch.Stop();

                await LogResponse(context, requestId.ToString(), stopwatch.ElapsedMilliseconds, responseBody, originalBodyStream);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                var exceptionTelemetry = new ExceptionTelemetry(ex)
                {
                    SeverityLevel = SeverityLevel.Error,
                    Timestamp = DateTimeOffset.UtcNow
                };
                exceptionTelemetry.Properties.Add("RequestId", requestId.ToString());
                exceptionTelemetry.Properties.Add("Path", context.Request.Path);
                exceptionTelemetry.Properties.Add("Method", context.Request.Method);
                try
                {
                    _telemetryClient.TrackException(exceptionTelemetry);
                }
                catch (Exception telemetryEx)
                {
                    // Telemetry should never break the request pipeline.
                    _logger.Warning(telemetryEx, "Failed to track exception telemetry for request {RequestId}", requestId);
                }

                // Log the exception with context before rethrowing
                _logger.Error(ex, "Request {RequestId} failed after {ElapsedMs}ms: {Method} {Path}. Exception: {ExceptionMessage}",
                    requestId, stopwatch.ElapsedMilliseconds, context.Request.Method, context.Request.Path, ex.Message);

                // Rethrow with additional context (analyzers require context on rethrow).
                throw new Exception(
                    $"Request {requestId} failed after {stopwatch.ElapsedMilliseconds}ms: {context.Request.Method} {context.Request.Path}",
                    ex);
            }
            finally
            {
                // Always restore the original body stream. If an exception is handled by upstream
                // middleware (e.g. UseExceptionHandler), it must write to a live stream.
                context.Response.Body = originalBodyStream;
            }
        }
    }

    private async Task LogRequest(HttpContext context, string requestId)
    {
        HttpRequest request = context.Request;
        request.EnableBuffering(); // Allow multiple reads of the request body

        string requestBody = await ReadBodyAsync(request.Body, MaxBodyLogSize);
        Dictionary<string, string> sanitizedHeaders = SanitizeHeaders(request.Headers);

        Serilog.Events.LogEventLevel logLevel = GetLogLevelForRequest(context);
        _logger.Write(logLevel,
            "HTTP Request {RequestId} | {Method} {Scheme}://{Host}{Path}{QueryString} | Headers: {@Headers} | Body: {Body}",
            requestId,
            request.Method,
            request.Scheme,
            request.Host,
            request.Path,
            request.QueryString,
            sanitizedHeaders,
            requestBody);

        request.Body.Position = 0; // Reset stream position for next middleware
    }

    private async Task LogResponse(HttpContext context, string requestId, long elapsedMs, Stream responseBody, Stream originalBodyStream)
    {
        HttpResponse response = context.Response;
        responseBody.Seek(0, SeekOrigin.Begin);
        
        string responseBodyText = await ReadBodyAsync(responseBody, MaxBodyLogSize);
        Dictionary<string, string> sanitizedHeaders = SanitizeHeaders(response.Headers);

        Serilog.Events.LogEventLevel logLevel = GetLogLevelForResponse(response.StatusCode);
        _logger.Write(logLevel,
            "HTTP Response {RequestId} | {Method} {Path} | Status: {StatusCode} | Duration: {ElapsedMs}ms | Headers: {@Headers} | Body: {Body}",
            requestId,
            context.Request.Method,
            context.Request.Path,
            response.StatusCode,
            elapsedMs,
            sanitizedHeaders,
            responseBodyText);

        responseBody.Seek(0, SeekOrigin.Begin);
        await responseBody.CopyToAsync(originalBodyStream);
    }

    private async Task<string> ReadBodyAsync(Stream stream, int maxSize)
    {
        try
        {
            using var reader = new StreamReader(
                stream,
                Encoding.UTF8,
                detectEncodingFromByteOrderMarks: false,
                bufferSize: 1024,
                leaveOpen: true);

            char[] buffer = new char[maxSize];
            int totalRead = await reader.ReadAsync(buffer, 0, maxSize);

            if (totalRead == 0)
            {
                return "[empty]";

            }
                

            string content = new string(buffer, 0, totalRead);
            // If we read up to the max size, indicate potential truncation without using synchronous Peek
            if (totalRead == maxSize)
            {
                content += "... [possibly truncated]";
            }
            return content;
        }
        catch (Exception ex)
        {
            return $"[Error reading body: {ex.Message}]";
        }
    }

    private Dictionary<string, string> SanitizeHeaders(IHeaderDictionary headers)
    {
        var sensitiveHeaders = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Authorization",
            "Cookie",
            "X-Api-Key",
            "Set-Cookie",
            "Proxy-Authorization",
            "WWW-Authenticate"
        };

        return headers
            .Where(h => !string.IsNullOrWhiteSpace(h.Value))
            .ToDictionary(
                h => h.Key,
                h => sensitiveHeaders.Contains(h.Key) ? "***REDACTED***" : h.Value.ToString(),
                StringComparer.OrdinalIgnoreCase);
    }

    private Serilog.Events.LogEventLevel GetLogLevelForRequest(HttpContext context)
    {
        // Health check endpoints can be at Debug level
        if (context.Request.Path.StartsWithSegments("/health") ||
            context.Request.Path.StartsWithSegments("/ping"))
        {

            
            return Serilog.Events.LogEventLevel.Debug;
        }

        return Serilog.Events.LogEventLevel.Information;
    }

    private Serilog.Events.LogEventLevel GetLogLevelForResponse(int statusCode)
    {
        return statusCode switch
        {
            >= 500 => Serilog.Events.LogEventLevel.Error,
            >= 400 => Serilog.Events.LogEventLevel.Warning,
            _ => Serilog.Events.LogEventLevel.Information
        };
    }

}
