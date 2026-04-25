using Application;
using Asp.Versioning;
using Asp.Versioning.Builder;
using HealthChecks.UI.Client;
using Infrastructure;
using Infrastructure.Database;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.RateLimiting;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Web.Api.MaskingOperators;
using Web.Api.Middleware;
using Hangfire;
using Microsoft.OpenApi.Models;
using Serilog.Sinks.Elasticsearch;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);


builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.log.json", optional: true, reloadOnChange: true);
    
if (builder.Environment.IsDevelopment())
{
    DotNetEnv.Env.Load(); // Loads .env file into process environment variable
}

builder.Configuration.AddEnvironmentVariables();

IConfiguration configuration = builder.Configuration.ReplaceEnvironmentVariables();


IConfiguration elasticConfig = builder.Configuration.GetSection("Serilog:WriteTo").GetChildren()
    .FirstOrDefault(s => s.GetValue<string>("Name") == "Elasticsearch")?
    .GetSection("Args");
ElasticsearchSinkOptions? elasticOptions = null;
string elasticNodeUri = elasticConfig?.GetValue<string>("nodeUris");
if (!string.IsNullOrWhiteSpace(elasticNodeUri) && Uri.TryCreate(elasticNodeUri, UriKind.Absolute, out Uri elasticUri))
{
    string indexFormat = elasticConfig?.GetValue<string>("indexFormat") ?? "PaymentProcessor-{0:yyyy.MM.dd}";
    elasticOptions = new ElasticsearchSinkOptions(elasticUri)
    {
        AutoRegisterTemplate = elasticConfig?.GetValue<bool>("autoRegisterTemplate") ?? true,
        NumberOfShards = elasticConfig?.GetValue<int>("numberOfShards") ?? 1,
        NumberOfReplicas = elasticConfig?.GetValue<int>("numberOfReplicas") ?? 1,
        IndexFormat = indexFormat,
        EmitEventFailure = EmitEventFailureHandling.WriteToSelfLog |
                           EmitEventFailureHandling.WriteToFailureSink |
                           EmitEventFailureHandling.RaiseCallback,
    };
}

builder.Host.UseSerilog((context, loggerConfig) => loggerConfig
    .WriteTo.Console(formatProvider: System.Globalization.CultureInfo.InvariantCulture)
    .ReadFrom.Configuration(configuration)
    .Enrich.WithSensitiveDataMasking(options =>
    {
        options.MaskingOperators = new List<IMaskingOperator>
        {
            new TotalMaskingOption(configuration),
            new PartialMaskOption(configuration)
        };
    }));
builder.Services.AddSwaggerGenWithAuth();

builder.Services
    .AddApplication(configuration)
    .AddPresentation(configuration)
    .AddInfrastructure(configuration);

// Configure global System.Text.Json options for case-insensitive property names
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNameCaseInsensitive = true;
});

// Add Application Insights telemetry
if (!string.IsNullOrEmpty(builder.Configuration["ApplicationInsights:ConnectionString"]))
{
    builder.Services.AddApplicationInsightsTelemetry();
}


// API Versioning
builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader();
})
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'V";
    options.SubstituteApiVersionInUrl = false;
});

// Rate limiting
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter("default", limiterOptions =>
    {
        limiterOptions.PermitLimit = 100;
        limiterOptions.Window = TimeSpan.FromMinutes(1);
        limiterOptions.QueueLimit = 0;
        limiterOptions.AutoReplenishment = true;
    });
});

string? otlpEndpoint = configuration["OpenTelemetry:Otlp:Endpoint"];

// OpenTelemetry
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource =>
        resource.AddService(serviceName: builder.Environment.ApplicationName,
                            serviceVersion: Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "1.0.0"))
    .WithMetrics(metrics =>
    {
        metrics.AddAspNetCoreInstrumentation();
        metrics.AddHttpClientInstrumentation();
        metrics.AddRuntimeInstrumentation();
        metrics.AddMeter(
            "Microsoft.AspNetCore.Hosting",
            "Microsoft.AspNetCore.Server.Kestrel",
            "System.Net.Http");
        if (!string.IsNullOrWhiteSpace(otlpEndpoint))
        {
            metrics.AddOtlpExporter(o => o.Endpoint = new Uri(otlpEndpoint));
        }
    })
    .WithTracing(tracing =>
    {
        tracing.AddAspNetCoreInstrumentation();
        tracing.AddHttpClientInstrumentation();
        if (!string.IsNullOrWhiteSpace(otlpEndpoint))
        {
            tracing.AddOtlpExporter(o => o.Endpoint = new Uri(otlpEndpoint));
        }
    });



// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("Default", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.Configure<RequestTimingOptions>(builder.Configuration.GetSection("RequestTiming"));

builder.Services.AddEndpoints(Assembly.GetExecutingAssembly());

bool skipMigrations = configuration.GetValue<bool>("SkipMigrations");

WebApplication app = builder.Build();

ApiVersionSet apiVersionSet = app.NewApiVersionSet()
    .HasApiVersion(new ApiVersion(1, 0))
    .HasApiVersion(new ApiVersion(2, 0))
    .ReportApiVersions()
    .Build();

RouteGroupBuilder api = app.MapGroup("api/v{version:apiVersion}")
    .WithApiVersionSet(apiVersionSet)
    .AllowAnonymous(); // Allow anonymous by default, endpoints can override with RequireAuthorization
app.MapEndpoints(api);

if (!skipMigrations)
{
    app.ApplyMigrations();
}

// Always enable Swagger UI (for troubleshooting, move back to dev-only for production)\

if (configuration.GetValue<bool>("AppSettings:SwaggerEnabled"))
{
    app.UseSwaggerWithUi();
}
app.UseRequestResponseLogging();
app.UseSerilogRequestLogging();

app.UseHangfireDashboardIfEnabled(); 
// Enable rate limiting
app.UseRateLimiter();

// Security headers (comment out if Swagger is blocked)
app.UseSecurityHeaders();

// Register ApiKeyMiddleware after CORS, Swagger, RateLimiter, and before Authentication
app.UseMiddleware<ApiKeyMiddleware>();
// Apply data encryption middleware to all API endpoints
app.UseMiddleware<DataEncryptionMiddleware>();
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseExceptionHandler();

app.MapHealthChecks("health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

// Liveness/readiness endpoints
app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready");

app.UseRequestResponseLogging();
app.UseRequestTiming();

app.UseCors("Default");


app.UseAuthentication();

app.UseAuthorization();


// Minimal API: controllers removed; endpoints are registered via AddEndpoints above.
// (If you add controllers back, re-enable app.MapControllers())

await app.RunAsync();

// REMARK: Required for functional and integration tests to work.
namespace Web.Api
{
    public partial class Program;
}
