// <copyright file="AppInitializationExtensions.cs" company="Emilio J Roldán">
// Copyright (c) Emilio J Roldán. All rights reserved.
// </copyright>

using SonarQubeReporter.Contexts;
using Microsoft.EntityFrameworkCore;

namespace SonarQubeReporter.Extensions;

/// <summary>
/// Provides extension methods for initializing application services, such as database migrations and Elasticsearch
/// index setup, during application startup.
/// </summary>
/// <remarks>These methods are designed to be called during the application startup process to ensure that
/// required services, such as the database and Elasticsearch, are properly initialized.</remarks>
public static class AppInitializationExtensions
{
    /// <summary>
    /// Initializes the database by applying any pending migrations and loading initial data if necessary.
    /// </summary>
    /// <remarks>This method performs the following actions: <list type="bullet"> <item> <description>Applies
    /// any pending database migrations to ensure the database schema is up to date.</description> </item> <item>
    /// <description>Loads initial data for MAC vendors if the corresponding table is empty.</description> </item>
    /// </list> The method logs the progress and results of these operations using the provided <paramref
    /// name="logger"/>.</remarks>
    /// <param name="app">The <see cref="IApplicationBuilder"/> used to configure the application's request pipeline.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public static async Task InitializeDatabaseAsync(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        var appContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        try
        {
            var dbContext = (DbContext)appContext;

            var pending = await dbContext.Database.GetPendingMigrationsAsync();

            if (pending.Any())
            {
                await dbContext.Database.MigrateAsync();
                logger.LogInformation("Applied {Pending} migrations: {Migrations}", pending.Count(), string.Join(", ", pending));
            }
            else
            {
                await dbContext.Database.EnsureCreatedAsync();
                logger.LogInformation("No pending migrations were found. Ensured the database schema exists.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error has occurred while initializing the database. Context: {Context}", nameof(InitializeDatabaseAsync));
            throw new InvalidOperationException("Failed to initialize the database. See inner exception for details.", ex);
        }
    }
}
