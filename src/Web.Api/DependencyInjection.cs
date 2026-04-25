using System.Text;
using System.Text.Json;
using Application.Documentation;
using Microsoft.IdentityModel.Tokens;
using SharedKernel.Utilities;
using Web.Api.Infrastructure;

namespace Web.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configuration)
    {

        // Register AppSettings and JwtSettings as options
       // services.Configure<AppSettings>(configuration.GetSection("AppSettings"));
        services
            .AddOptions<AppSettings>()
            .BindConfiguration("AppSettings")
            .ValidateDataAnnotations()
            .ValidateOnStart();
        
        services
            .AddHttpContextAccessor()
            //.AddScoped<CurrentUserMiddleware>()
            .AddScoped<ResponseCodesDocumentation>()
            .AddScoped<AuthDocumentation>();
        // CORS
        services
            .AddCorsPolicy(configuration)
            .AddJwtAuth(configuration);

        
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        // REMARK: If you want to use Controllers, you'll need this.
        services.AddControllers();

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
    internal static IServiceCollection AddJwtAuth(this IServiceCollection services, IConfiguration configuration)
    {
        // Load JWT settings - throw exception if not configured properly
        JwtSettings jwtSettings = configuration.GetSection("AppSettings:Jwt").Get<JwtSettings>();
        
        if (jwtSettings == null || string.IsNullOrWhiteSpace(jwtSettings.SecretKey))
        {
            throw new InvalidOperationException("JWT settings are not configured properly. Please check appsettings.json.");
        }

        services
            .AddAuthentication(authentication =>
            {
                authentication.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                authentication.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                byte[] key = Encoding.UTF8.GetBytes(jwtSettings.SecretKey);
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,
                    ValidateLifetime = true,
                    RoleClaimType = AppClaims.Role,
                    NameClaimType = AppClaims.UserId,
                    ClockSkew = TimeSpan.Zero
                };

                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        ILoggerFactory loggerFactory = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>();
                        ILogger logger = loggerFactory.CreateLogger("JwtBearer");
                        logger.LogWarning(context.Exception, "JWT authentication failed.");
                        return Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        context.HandleResponse();

                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";

                        var errorResponse = new
                        {
                            error = "Unauthorized",
                            message = "You are not authorized"
                        };

                        return context.Response.WriteAsJsonAsync(errorResponse);
                    },
                    OnForbidden = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        context.Response.ContentType = "application/json";
                        string result = JsonSerializer.Serialize(new { message = "You are not authorized to access this resource." });
                        return context.Response.WriteAsync(result);
                    },
                    OnMessageReceived = context =>
                    {
                        // Prefer access token from HttpOnly cookie for browser-based auth.
                        string tokenFromCookie = context.Request.Cookies[jwtSettings.AccessTokenCookieName];
                        if (!string.IsNullOrWhiteSpace(tokenFromCookie))
                        {
                            context.Token = tokenFromCookie.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                                ? tokenFromCookie[7..].Trim()
                                : tokenFromCookie.Trim();

                            return Task.CompletedTask;
                        }

                        // Fallback to Authorization header.
                        string authorization = context.Request.Headers.Authorization.ToString();
                        if (!string.IsNullOrWhiteSpace(authorization) && authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                        {
                            context.Token = authorization[7..].Trim();
                            return Task.CompletedTask;
                        }

                        // Support query token for websocket/notifications scenarios.
                        string accessToken = context.Request.Query["access_token"];

                        if (!string.IsNullOrEmpty(accessToken) &&
                            context.HttpContext.Request.Path.StartsWithSegments("/notifications"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            });
        return services;
    }

    private static IServiceCollection AddCorsPolicy(this IServiceCollection services, IConfiguration configuration)
    {
        CorsSettings corsSettings = configuration.GetSection("CorsSettings").Get<CorsSettings>();
        
        services.AddCors(options =>
        {
            options.AddPolicy("_myAllowSpecificOrigins", policy =>
            {
                policy.WithOrigins(corsSettings?.AllowedOrigins.ToArray()!)
                      .WithMethods(corsSettings?.AllowedMethods.ToArray()!)
                      .AllowCredentials();
            });
        });
        
        return services;
    }

}
