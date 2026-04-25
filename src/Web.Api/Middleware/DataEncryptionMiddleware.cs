namespace Web.Api.Middleware;

public class DataEncryptionMiddleware(
    RequestDelegate next,
    IOptions<AppSettings> settings,
    ILogger<DataEncryptionMiddleware> logger,
    IServiceScopeFactory serviceScopeFactory)
{
    private readonly RequestDelegate _next = next;
    private readonly AppSettings _settings = settings.Value;
    private readonly ILogger<DataEncryptionMiddleware> _logger = logger;
    private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;
    private const string ApiKey = "x-api-key";

    // Helper to check whitelist for unencrypted response
    private bool IsUnencryptedWhitelistEndpoint(PathString path)
    {
        if (_settings.WhitelistForUnencryptedResponse == null)
        {
            return false;
        }
        return _settings.WhitelistForUnencryptedResponse.Any(p => path.StartsWithSegments(p, StringComparison.OrdinalIgnoreCase));
    }

    public async Task Invoke(HttpContext context)
    {
        
        // Skip encryption and authentication for whitelisted endpoints
        if (IsWhitelistedEndpoint(context.Request.Path))
        {
            await _next(context);
            return;
        }

        if (_settings.EncryptResponseData && !IsUnencryptedWhitelistEndpoint(context.Request.Path))
        {
            var stopwatch = Stopwatch.StartNew();
            Stream originalBodyStream = context.Response.Body;
            try
            {
                if (!context.Request.Headers.TryGetValue(ApiKey, out StringValues extractedApiKey))
                {
                    context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    await context.Response.WriteAsJsonAsync(new { error = "Unauthorized", message = "A valid API key is required." });
                    return;
                }

                using var memoryStream = new MemoryStream();
                context.Response.Body = memoryStream;
                await _next(context);

                memoryStream.Seek(0, SeekOrigin.Begin);

                string responseBodyText;
                using (var reader = new StreamReader(memoryStream))
                {
                    responseBodyText = await reader.ReadToEndAsync();
                }

                if (string.IsNullOrWhiteSpace(extractedApiKey.ToString()))
                {
                    context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                    await context.Response.WriteAsync("Invalid API Key");
                    return;
                }
                IServiceScope scope = _serviceScopeFactory.CreateScope();
                IAuthService authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
                Result<GetApiClientResponse> client = await authService.GetClientByKeyAsync(extractedApiKey.ToString()!, CancellationToken.None);
                if (!client.IsSuccess || client.Data == null ||
                    string.IsNullOrWhiteSpace(client.Data.ClientKey) ||
                    string.IsNullOrWhiteSpace(client.Data.ClientIv))
                {
                    context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                    await context.Response.WriteAsync("Invalid Client Key");
                    return;
                }

                string? encryptedData = ServiceHelper.AesJsonEncryption(responseBodyText, client.Data.SecretKey, client.Data.ClientIv);

                if (string.IsNullOrWhiteSpace(encryptedData))
                {
                    context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                    await context.Response.WriteAsync("Invalid Encryption Key");
                    return;
                }

                string jsonData = JsonSerializer.Serialize(new { Data = encryptedData });

                _logger.LogInformation("ResponseBody: {EncryptedData}", encryptedData);

                context.Response.ContentType = "application/json; charset=UTF-8";
                context.Response.ContentLength = Encoding.UTF8.GetByteCount(jsonData);

                // Use StreamWriter to write the encrypted data to the response stream
                await using var writer = new StreamWriter(originalBodyStream, new UTF8Encoding(false), leaveOpen: true);
                await writer.WriteAsync(jsonData);
                await writer.FlushAsync();
            }
            finally
            {
                context.Response.Body = originalBodyStream;
            }

            stopwatch.Stop();
            double elapsedTime = stopwatch.ElapsedMilliseconds;
            _logger.LogInformation("EncryptResponseData Elapsed Time: {ElapsedTimeMs} ms", elapsedTime);
        }
        else
        {
            await _next(context);
        }
    }

    private  bool IsWhitelistedEndpoint(PathString path)
    {   
        return _settings?.WhitelistedEndpoints.Any(p => path.StartsWithSegments(p, StringComparison.OrdinalIgnoreCase)) ?? false;        
    }
}
