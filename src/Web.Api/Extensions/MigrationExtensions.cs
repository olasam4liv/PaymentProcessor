using Infrastructure.Database;
using Npgsql;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Microsoft.Extensions.Configuration;
using SharedKernel.Utilities;

namespace Web.Api.Extensions;

public static class MigrationExtensions
{
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using IServiceScope scope = app.ApplicationServices.CreateScope();

        using ApplicationDbContext dbContext =
            scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        ILogger<Program> logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        IHostEnvironment environment = scope.ServiceProvider.GetRequiredService<IHostEnvironment>();
        IConfiguration configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        string[] pendingMigrations = dbContext.Database.GetPendingMigrations().ToArray();
        if (!pendingMigrations.Any())
        {
            SeedApiClientsAsync(dbContext, configuration, environment, logger).Wait();
            return;
        }

        logger.LogInformation("Applying {MigrationCount} pending migrations.", pendingMigrations.Length);

        try
        {
            dbContext.Database.Migrate();
            SeedApiClientsAsync(dbContext, configuration, environment, logger).Wait();
        }
        catch (PostgresException exception)
            when (exception.SqlState == "42P07")
        {
            if (environment.IsDevelopment())
            {
                logger.LogWarning(
                    exception,
                    "Skipping automatic migrations in Development due to schema/history drift. " +
                    "Set SkipMigrations=true for this run, then align local DB (drop/recreate or history fix)."
                );
                return;
            }

            throw new InvalidOperationException(
                "Database schema conflict detected while applying migrations. " +
                "An object already exists but migration history indicates it is pending. " +
                "For local development, drop and recreate the database, or set SkipMigrations=true and align migration history manually.",
                exception);
        }
    }

    private static async Task SeedApiClientsAsync(
        ApplicationDbContext dbContext,
        IConfiguration configuration,
        IHostEnvironment environment,
        ILogger<Program> logger,
        CancellationToken cancellationToken = default)
    {
        try
        {
            IConfigurationSection seedConfig = configuration.GetSection("AppSettings:Seed:ApiClients");
            if (!seedConfig.Exists())
            {
                logger.LogDebug("No API client seed configuration found.");
                return;
            }

            List<SeedApiClientConfig>? seedClients = seedConfig.Get<List<SeedApiClientConfig>>();
            if (seedClients == null || seedClients.Count == 0)
            {
                logger.LogDebug("API client seed configuration is empty.");
                return;
            }

            foreach (SeedApiClientConfig seedClient in seedClients)
            {
                if (string.IsNullOrWhiteSpace(seedClient.Email) || string.IsNullOrWhiteSpace(seedClient.Name))
                {
                    logger.LogWarning("Skipping invalid seed client configuration: Email or Name is empty.");
                    continue;
                }

                string email = seedClient.Email.Trim();
                string name = seedClient.Name.Trim();
                string? configuredClientKey = environment.IsDevelopment() && !string.IsNullOrWhiteSpace(seedClient.ClientKey)
                    ? seedClient.ClientKey.Trim()
                    : null;

                ApiClient? existingClient = await dbContext.ApiClients
                    .FirstOrDefaultAsync(c => c.Email == email, cancellationToken)
                    .ConfigureAwait(false);

                if (existingClient is not null)
                {
                    bool updated = false;

                    if (!string.Equals(existingClient.Name, name, StringComparison.Ordinal))
                    {
                        existingClient.Name = name;
                        updated = true;
                    }

                    if (!string.IsNullOrWhiteSpace(configuredClientKey) &&
                        !string.Equals(existingClient.ClientKey, configuredClientKey, StringComparison.Ordinal))
                    {
                        bool keyAlreadyUsed = await dbContext.ApiClients
                            .AnyAsync(
                                c => c.Email != email && c.ClientKey == configuredClientKey,
                                cancellationToken)
                            .ConfigureAwait(false);

                        if (keyAlreadyUsed)
                        {
                            logger.LogWarning(
                                "Skipping configured ClientKey for API client '{Email}' because it is already used by another client.",
                                email);
                        }
                        else
                        {
                            existingClient.ClientKey = configuredClientKey;
                            updated = true;
                        }
                    }

                    if (updated)
                    {
                        logger.LogInformation(
                            "Updated seeded API client: Email='{Email}', Name='{Name}', ClientKey='{ClientKey}'",
                            existingClient.Email,
                            existingClient.Name,
                            existingClient.ClientKey);
                    }
                    else
                    {
                        logger.LogDebug("API client with email '{Email}' already exists. Skipping seed.", email);
                    }

                    continue;
                }

                ApiClient newApiClient = new()
                {
                    Email = email,
                    Name = name,
                    ClientKey = configuredClientKey ?? ServiceHelper.GenerateHexToken(20),
                    SecretKey = ServiceHelper.GenerateSecretCode(16),
                    Iv = ServiceHelper.GenerateSecretCode(16),
                    IsActive = true
                };

                await dbContext.ApiClients.AddAsync(newApiClient, cancellationToken).ConfigureAwait(false);
                logger.LogInformation(
                    "Seeding API client: Email='{Email}', Name='{Name}', ClientKey='{ClientKey}'",
                    newApiClient.Email,
                    newApiClient.Name,
                    newApiClient.ClientKey);
            }

            await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            logger.LogInformation("API client seeding completed successfully.");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while seeding API clients. Seeding process will fail.");
            throw new InvalidOperationException("Failed to seed API clients. See inner exception for details.", exception);
        }
    }

    private sealed class SeedApiClientConfig
    {
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string ClientKey { get; set; } = string.Empty;
    }
}
