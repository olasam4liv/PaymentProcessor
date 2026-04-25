using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SharedKernel.Utilities.Interfaces;

namespace SharedKernel.Utilities;

[System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Instantiated by dependency injection container")]
internal sealed class HttpClientHelper(
    ILogger<HttpClientHelper> logger,
    IHttpClientFactory httpClientFactory) : IHttpClientHelper
{
    private readonly ILogger<HttpClientHelper> _logger = logger;
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly Action<ILogger, string, string, string, Exception?> LogSendingRequest =
        LoggerMessage.Define<string, string, string>(LogLevel.Information,
            new EventId(1, nameof(LogSendingRequest)),
            "Sending HTTP request to {Url} with method {Method}{Payload}");

    private static readonly Action<ILogger, string, int, string, Exception?> LogReceivedResponse =
        LoggerMessage.Define<string, int, string>(LogLevel.Information,
            new EventId(2, nameof(LogReceivedResponse)),
            "Received response from {Url} in {ElapsedMs}ms: {Response}");

    private static readonly Action<ILogger, string, int, Exception?> LogRequestFailed =
        LoggerMessage.Define<string, int>(LogLevel.Warning,
            new EventId(3, nameof(LogRequestFailed)),
            "Request to {Url} failed with status code {StatusCode}");

    private static readonly Action<ILogger, string, int, Exception?> LogRequestException =
        LoggerMessage.Define<string, int>(LogLevel.Error,
            new EventId(4, nameof(LogRequestException)),
            "External service exception for {Url} after {ElapsedMs}ms");

    private static readonly Action<ILogger, string, string, string, Exception?> LogSendingXmlRequest =
        LoggerMessage.Define<string, string, string>(LogLevel.Information,
            new EventId(5, nameof(LogSendingXmlRequest)),
            "Sending XML HTTP request to {Url} with method {Method}{Payload}");

    private static readonly Action<ILogger, string, int, string, Exception?> LogReceivedXmlResponse =
        LoggerMessage.Define<string, int, string>(LogLevel.Information,
            new EventId(6, nameof(LogReceivedXmlResponse)),
            "Received XML response from {Url} in {ElapsedMs}ms: {Response}");

    private static readonly Action<ILogger, string, int, Exception?> LogXmlRequestFailed =
        LoggerMessage.Define<string, int>(LogLevel.Warning,
            new EventId(7, nameof(LogXmlRequestFailed)),
            "XML request to {Url} failed with status code {StatusCode}");

    private static readonly Action<ILogger, string, int, Exception?> LogXmlRequestException =
        LoggerMessage.Define<string, int>(LogLevel.Error,
            new EventId(8, nameof(LogXmlRequestException)),
            "External XML service exception for {Url} after {ElapsedMs}ms");

    private static bool IsWriteMethod(HttpMethod method) =>
        method == HttpMethod.Post || method == HttpMethod.Put || method == HttpMethod.Patch;


    public Task<T?> MakeAPIRequestAsync<T>(
        string url,
        HttpMethod method,
        object? payload = null,
        Dictionary<string, string>? headers = null,
        bool isForm = false,
        TimeSpan? timeout = null) =>
        Uri.TryCreate(url, UriKind.Absolute, out Uri? requestUri)
            ? MakeApiRequestInternal<T>(requestUri, method, payload, headers, isForm, timeout)
            : Task.FromResult<T?>(default);

    public Task<T?> MakeAPIRequestAsync<T>(
        Uri url,
        HttpMethod method,
        object? payload = null,
        Dictionary<string, string>? headers = null,
        bool isForm = false,
        TimeSpan? timeout = null) =>
        MakeApiRequestInternal<T>(url, method, payload, headers, isForm, timeout);

    private async Task<T?> MakeApiRequestInternal<T>(
        Uri url,
        HttpMethod method,
        object? payload,
        Dictionary<string, string>? headers,
        bool isForm,
        TimeSpan? timeout)
    {
        DateTime startTime = DateTime.UtcNow;
        string? payloadLog = null;
        try
        {
            using HttpClient client = _httpClientFactory.CreateClient(nameof(HttpClientHelper));
            client.Timeout = timeout ?? TimeSpan.FromSeconds(60);
            client.DefaultRequestHeaders.Connection.Add("keep-alive");

            if (headers is { Count: > 0 })
            {
                foreach (KeyValuePair<string, string> header in headers)
                {
                    client.DefaultRequestHeaders.Add(header.Key, header.Value);
                }
            }

            using HttpRequestMessage request = new(method, url);

            if (payload is not null && IsWriteMethod(method))
            {
                if (isForm && payload is Dictionary<string, string> formData)
                {
                    request.Content = new FormUrlEncodedContent(formData);
                    payloadLog = string.Join("&", formData.Select(kv => $"{kv.Key}={kv.Value}"));
                }
                else
                {
                    string jsonPayload = JsonSerializer.Serialize(payload);
                    request.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                    payloadLog = jsonPayload;
                }
            }

            LogSendingRequest(_logger, url.ToString(), method.ToString(), payloadLog != null ? $", payload: {payloadLog}" : "", null);

            HttpResponseMessage response = await client.SendAsync(request).ConfigureAwait(false);
            string responseData = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            TimeSpan elapsed = DateTime.UtcNow - startTime;
            LogReceivedResponse(_logger, url.ToString(), (int)elapsed.TotalMilliseconds, responseData, null);

            if (!response.IsSuccessStatusCode)
            {
                LogRequestFailed(_logger, url.ToString(), (int)response.StatusCode, null);
                return default;
            }

            T? result = JsonSerializer.Deserialize<T>(responseData, JsonOptions);
            return result;
        }
        catch (HttpRequestException ex)
        {
            TimeSpan elapsed = DateTime.UtcNow - startTime;
            LogRequestException(_logger, url.ToString(), (int)elapsed.TotalMilliseconds, ex);
            return default;
        }
        catch (TaskCanceledException ex)
        {
            TimeSpan elapsed = DateTime.UtcNow - startTime;
            LogRequestException(_logger, url.ToString(), (int)elapsed.TotalMilliseconds, ex);
            return default;
        }
        catch (JsonException ex)
        {
            TimeSpan elapsed = DateTime.UtcNow - startTime;
            LogRequestException(_logger, url.ToString(), (int)elapsed.TotalMilliseconds, ex);
            return default;
        }
    }


    public Task<string?> MakeXmlRequestAsync(
        string url,
        HttpMethod method,
        string? payload = null,
        Dictionary<string, string>? headers = null,
        TimeSpan? timeout = null) =>
        Uri.TryCreate(url, UriKind.Absolute, out Uri? requestUri)
            ? MakeXmlRequestInternal(requestUri, method, payload, headers, timeout)
            : Task.FromResult<string?>(null);

    public Task<string?> MakeXmlRequestAsync(
        Uri url,
        HttpMethod method,
        string? payload = null,
        Dictionary<string, string>? headers = null,
        TimeSpan? timeout = null) =>
        MakeXmlRequestInternal(url, method, payload, headers, timeout);

    private async Task<string?> MakeXmlRequestInternal(
        Uri url,
        HttpMethod method,
        string? payload,
        Dictionary<string, string>? headers,
        TimeSpan? timeout)
    {
        DateTime startTime = DateTime.UtcNow;
        try
        {
            using HttpClient client = _httpClientFactory.CreateClient();
            client.Timeout = timeout ?? TimeSpan.FromSeconds(60);
            client.DefaultRequestHeaders.Connection.Add("keep-alive");

            if (headers is { Count: > 0 })
            {
                foreach (KeyValuePair<string, string> header in headers)
                {
                    client.DefaultRequestHeaders.Add(header.Key, header.Value);
                }
            }

            using HttpRequestMessage request = new(method, url);
            request.Headers.TryAddWithoutValidation("Content-Type", "text/xml");

            if (payload is not null && IsWriteMethod(method))
            {
                request.Content = new StringContent(payload, Encoding.UTF8, "text/xml");
            }

            LogSendingXmlRequest(_logger, url.ToString(), method.ToString(), payload != null ? $", payload: {payload}" : "", null);

            HttpResponseMessage response = await client.SendAsync(request).ConfigureAwait(false);
            string responseData = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            TimeSpan elapsed = DateTime.UtcNow - startTime;
            LogReceivedXmlResponse(_logger, url.ToString(), (int)elapsed.TotalMilliseconds, responseData, null);

            if (!response.IsSuccessStatusCode)
            {
                LogXmlRequestFailed(_logger, url.ToString(), (int)response.StatusCode, null);
                return null;
            }

            return responseData;
        }
        catch (HttpRequestException ex)
        {
            TimeSpan elapsed = DateTime.UtcNow - startTime;
            LogXmlRequestException(_logger, url.ToString(), (int)elapsed.TotalMilliseconds, ex);
            return null;
        }
        catch (TaskCanceledException ex)
        {
            TimeSpan elapsed = DateTime.UtcNow - startTime;
            LogXmlRequestException(_logger, url.ToString(), (int)elapsed.TotalMilliseconds, ex);
            return null;
        }
    }
}

