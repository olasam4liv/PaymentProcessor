namespace Web.Api.Middleware;


/// <summary>
/// Middleware that enforces API key authentication for incoming requests, with configurable
/// whitelist paths for public endpoints such as Swagger, health checks, and documentation URLs.
/// </summary>
public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly AppSettings _settings;
    private readonly ILogger<ApiKeyMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApiKeyMiddleware"/> class.
    /// </summary>
    /// <param name="next">The next middleware in the pipeline.</param>
    /// <param name="appSettings">Bound application settings containing API key configuration.</param>
    /// <param name="logger">Logger instance for diagnostics.</param>
    public ApiKeyMiddleware(
        RequestDelegate next,
        IOptions<AppSettings> appSettings,
        ILogger<ApiKeyMiddleware> logger)
    {
        _next = next;
        _settings = appSettings.Value;
        _logger = logger;
    }

    /// <summary>
    /// Validates the incoming request against API key requirements unless the path is whitelisted.
    /// </summary>
    /// <param name="context">The current HTTP context.</param>
    /// <param name="authService">Service for validating API client keys (injected per-request).</param>
    public async Task InvokeAsync(HttpContext context, IAuthService authService)
    {
       
        if (!_settings.ApiKey.Enabled)
        {           
            await _next(context);
            return;
        }

        if (IsWhitelistedPath(context.Request.Path))
        {           
            await _next(context);
            return;
        }

        // Skip API key validation if request has a valid Bearer token in Authorization header
        //var authHeader = context.Request.Headers.Authorization.FirstOrDefault();
        //if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        //{
        //    _logger.LogDebug("Request contains Bearer token, skipping API key validation for {Path}", context.Request.Path);
        //    await _next(context);
        //    return;
        //}

        // Also skip if user is already authenticated (e.g., via JWT after middleware chain)
        if (context.User?.Identity?.IsAuthenticated == true)
        {           
            await _next(context);
            return;
        }

        string providedKey = GetProvidedKey(context);
        if (string.IsNullOrWhiteSpace(providedKey))
        {
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Unauthorized",
                message = "A valid API key is required."
            });
            return;
        }

        bool keyExists = await authService.ValidateClientAsync(providedKey, context.RequestAborted);
        if (!keyExists)
        {
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Unauthorized",
                message = "A valid API key is required."
            });
            return;
        }

        // Get client details for context
        Result<GetApiClientResponse> clientResult = await authService.GetClientByKeyAsync(providedKey, context.RequestAborted);
        if (!clientResult.IsSuccess)
        {          
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Unauthorized",
                message = "A valid API key is required."
            });
            return;
        }       

        await _next(context);
    }

    private string? GetProvidedKey(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue(_settings.ApiKey.HeaderName, out StringValues headerValues))
        {
            string headerKey = headerValues.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(headerKey))
            {
                return headerKey;
            }
        }

        if (context.Request.Query.TryGetValue(_settings.ApiKey.HeaderName, out StringValues queryValues))
        {
            string queryKey = queryValues.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(queryKey))
            {
                return queryKey;
            }
        }

        return null;
    }

    private bool IsWhitelistedPath(PathString path)
    {
        // DEBUG LOGGING: Log every path checked for whitelisting
        _logger.LogInformation("ApiKeyMiddleware: Checking if path is whitelisted: {Path}", path);
        // common framework endpoints
        if (path.StartsWithSegments("/swagger") ||
            path.StartsWithSegments("/swagger-ui") ||
            path.StartsWithSegments("/health") ||
            path.StartsWithSegments("/hangfire") ||
            path.StartsWithSegments("/metrics") ||
            path.StartsWithSegments("/job") ||
            path.StartsWithSegments("/favicon.ico") ||
            path.Equals("/"))
        {
            _logger.LogInformation("ApiKeyMiddleware: Path {Path} is whitelisted by built-in rule.", path);
            return true;
        }

        // Whitelisted endpoints from config may be plain paths or absolute URLs.
        // Normalize each to a PathString with a leading '/'.
        if (_settings.WhitelistedEndpoints != null && _settings.WhitelistedEndpoints.Any())
        {
            foreach (string docUrl in _settings.WhitelistedEndpoints)
            {
                if (string.IsNullOrWhiteSpace(docUrl))
                {
                    continue;
                }

                string normalized = NormalizeToPath(docUrl);
                var docPath = new PathString(normalized);

                // Accept exact match or segment prefix
                if (path.Equals(docPath) || path.StartsWithSegments(docPath))
                {
                    _logger.LogInformation("ApiKeyMiddleware: Path {Path} is whitelisted by config: {DocPath}", path, docPath);
                    return true;
                }
            }
        }

        _logger.LogInformation("ApiKeyMiddleware: Path {Path} is NOT whitelisted.", path);
        return false;
    }

    private static string NormalizeToPath(string url)
    {
        string trimmed = url.Trim();

        // If absolute URL, use its path component
        if (Uri.TryCreate(trimmed, UriKind.Absolute, out Uri absolute))
        {
            string p = absolute.AbsolutePath;
            return p.StartsWith('/') ? p : "/" + p;
        }

        // Otherwise, ensure leading slash for path strings
        return trimmed.StartsWith('/') ? trimmed : "/" + trimmed;
    }
}
