using Microsoft.Extensions.Configuration;
using Application.Abstractions.Authentication;
using Domain.Dtos;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Scan(scan => scan.FromAssembliesOf(typeof(DependencyInjection))
            .AddClasses(classes => classes.AssignableTo(typeof(IQueryHandler<,>)), publicOnly: false)
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            .AddClasses(classes => classes.AssignableTo(typeof(ICommandHandler<>)), publicOnly: false)
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            .AddClasses(classes => classes.AssignableTo(typeof(ICommandHandler<,>)), publicOnly: false)
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            .AddClasses(classes => classes.AssignableTo(typeof(IResponseCommandHandler<,>)), publicOnly: false)
                .AsImplementedInterfaces()
                .WithScopedLifetime());

        static bool HasClosedGenericRegistration(IServiceCollection collection, Type openGenericType) =>
            collection.Any(d =>
                d.ServiceType.IsGenericType &&
                !d.ServiceType.ContainsGenericParameters &&
                d.ServiceType.GetGenericTypeDefinition() == openGenericType);

        if (HasClosedGenericRegistration(services, typeof(ICommandHandler<,>)))
        {
            services.Decorate(typeof(ICommandHandler<,>), typeof(ValidationDecorator.CommandHandler<,>));
            services.Decorate(typeof(ICommandHandler<,>), typeof(LoggingDecorator.CommandHandler<,>));
            services.Decorate(typeof(ICommandHandler<,>), typeof(PerformanceDecorator.CommandHandler<,>));
        }

        if (HasClosedGenericRegistration(services, typeof(ICommandHandler<>)))
        {
            services.Decorate(typeof(ICommandHandler<>), typeof(ValidationDecorator.CommandBaseHandler<>));
            services.Decorate(typeof(ICommandHandler<>), typeof(LoggingDecorator.CommandBaseHandler<>));
            services.Decorate(typeof(ICommandHandler<>), typeof(PerformanceDecorator.CommandBaseHandler<>));
        }

        if (HasClosedGenericRegistration(services, typeof(IQueryHandler<,>)))
        {
            services.Decorate(typeof(IQueryHandler<,>), typeof(LoggingDecorator.QueryHandler<,>));
            services.Decorate(typeof(IQueryHandler<,>), typeof(PerformanceDecorator.QueryHandler<,>));
        }

        services.Scan(scan => scan.FromAssembliesOf(typeof(DependencyInjection))
            .AddClasses(classes => classes.AssignableTo(typeof(IDomainEventProcessor<>)), publicOnly: false)
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        services.Scan(scan => scan.FromAssembliesOf(typeof(DependencyInjection))
            .AddClasses(classes => classes.AssignableTo<IIntegrationEventMapper>(), publicOnly: false)
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, includeInternalTypes: true);
        services.AddValidatorsFromAssembly(typeof(ProcessPaymentDto).Assembly, includeInternalTypes: true);

        services.AddMemoryCache();

        string? redisConnectionString = configuration.GetConnectionString("Redis");

        if (string.IsNullOrWhiteSpace(redisConnectionString))
        {
            services.AddDistributedMemoryCache();
        }
        else
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnectionString;
                options.InstanceName = "PaymentProcessor:";
            });
        }

        services.AddScoped<ICacheService, CacheService>();
        services.AddScoped<IEncryptionService, EncryptionService>();
        services.AddScoped<IPaymentProtectionService, PaymentProtectionService>();
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}
