using System;
using System.Text;
using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Domain.Entities;
using Infrastructure.Authentication;
using Infrastructure.Authorization;
using Infrastructure.BackgroundJobs;
using Infrastructure.Database;
using Infrastructure.DomainEvents;
using Infrastructure.Messaging;
using Infrastructure.Outbox;
using Infrastructure.Services;
using Infrastructure.Time;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using SharedKernel;
using SharedKernel.Interfaces;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration) =>
        services
            .AddSharedKernel()
            .AddServices()
            .AddDatabase(configuration)
                .AddHealthMonitoring()
            .AddAuthenticationInternal()
            .AddAuthorizationInternal()
            .AddMessaging(configuration)
            .AddBackgroundJobService(configuration);

    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        services.AddTransient<IDomainEventsDispatcher, DomainEventsDispatcher>();

        // Outbox processor
        services.AddHostedService<OutboxProcessor>();

        return services;
    }

    private static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ApplicationDbContext>(
            options => options
                .UseNpgsql(connectionString, npgsqlOptions =>
                    npgsqlOptions.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Default)));

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

        return services;
    }

    private static IServiceCollection AddHealthMonitoring(this IServiceCollection services)
    {
        services
            .AddHealthChecks()
            .AddDbContextCheck<ApplicationDbContext>("database");

        return services;
    }

    private static IServiceCollection AddAuthenticationInternal(
        this IServiceCollection services)
    {
        services
            .AddIdentityCore<User>(options =>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireDigit = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.AllowedForNewUsers = true;
                options.User.RequireUniqueEmail = true;
                
                // Email confirmation settings
                options.SignIn.RequireConfirmedEmail = false; // Set to true to require email confirmation before login
                options.Tokens.EmailConfirmationTokenProvider = TokenOptions.DefaultEmailProvider;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders(); // Required for email confirmation tokens

        // services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        //     .AddJwtBearer(o =>
        //     {
        //         o.RequireHttpsMetadata = false;
        //         o.TokenValidationParameters = new TokenValidationParameters
        //         {
        //             IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Secret"]!)),
        //             ValidIssuer = configuration["Jwt:Issuer"],
        //             ValidAudience = configuration["Jwt:Audience"],
        //             ClockSkew = TimeSpan.Zero
        //         };
        //     });

        services.AddHttpContextAccessor();
        services.AddScoped<IUserContext, Infrastructure.Authentication.UserContext>();
        services.AddSingleton<ITokenProvider, Infrastructure.Authentication.TokenProvider>();
        services.AddScoped<IIdentityService, Infrastructure.Authentication.IdentityService>();

        return services;
    }

    private static IServiceCollection AddAuthorizationInternal(this IServiceCollection services)
    {
        // Register authorization and add a policy for the Hangfire dashboard.
        services.AddAuthorization(options =>
        {
            // Require Admin role for viewing Hangfire dashboard by default. You can change this
            // to a permission-based requirement if you use PermissionProvider.
            options.AddPolicy("HangfireDashboard", policy => policy.RequireRole("Admin"));
        });

        services.AddScoped<PermissionProvider>();

        services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();

        services.AddTransient<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();

        return services;
    }

    private static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration configuration)
    {
        string? rabbitHost = configuration["RabbitMQ:Host"] ?? configuration["RabbitMQ__Host"];
        string? rabbitUser = configuration["RabbitMQ:Username"] ?? configuration["RabbitMQ__Username"];
        string? rabbitPass = configuration["RabbitMQ:Password"] ?? configuration["RabbitMQ__Password"];

        if (!string.IsNullOrWhiteSpace(rabbitHost))
        {
            services.AddMassTransit(x =>
            {
                x.SetKebabCaseEndpointNameFormatter();

                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(rabbitHost, h =>
                    {
                        if (!string.IsNullOrEmpty(rabbitUser))
                        {
                            h.Username(rabbitUser);
                        }
                        if (!string.IsNullOrEmpty(rabbitPass))
                        {
                            h.Password(rabbitPass);
                        }
                    });
                });
            });

            services.AddScoped<IEventBus, MassTransitEventBus>();
        }
        else
        {
            services.AddSingleton<IEventBus, InMemoryEventBus>();
        }

        return services;
    }

    private static IServiceCollection AddBackgroundJobService(this IServiceCollection services, IConfiguration configuration)
    {
        IConfiguration jobsConfig = configuration.GetSection("AppSettings:BackgroundJobs");
        bool useHangfire = jobsConfig.GetValue<bool>("UseHangfire");
        bool enableHangfire = jobsConfig.GetValue<bool>("EnableHangfire");

        if (useHangfire && enableHangfire)
        {
            // Register Hangfire and the Hangfire implementation
            // services.AddHangfire(...); // Add your Hangfire setup here
            services.AddScoped<IBackgroundJobService, HangfireJobService>();
        }
        

        return services;
    }
}
