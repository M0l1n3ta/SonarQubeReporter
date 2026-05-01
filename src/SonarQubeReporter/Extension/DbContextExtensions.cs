// <copyright file="DbContextExtensions.cs" author="Emilio J Roldán">
// Copyright (c) Emilio J Roldán. All rights reserved.
// </copyright>

namespace SonarQubeReporter.Extensions;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SonarQubeReporter.Contexts;

/// <summary>
/// Extension methods for configuring DbContexts.
/// </summary>
public static class DbContextExtensions
{
    /// <summary>
    /// Adds DbContext configurations to the specified service collection.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add the DbContext configurations to.</param>
    /// <param name="configuration">The <see cref="IConfiguration"/> containing the connection string.</param>
    /// <returns>The modified <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddDatabaseContexts(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SonarQubeReporterCS")!
            .Replace("{DB_PASSWORD}", Environment.GetEnvironmentVariable("DB_PASSWORD") ?? string.Empty);

        // Add DbContext
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.EnableRetryOnFailure();
            }));

        return services;
    }
}
