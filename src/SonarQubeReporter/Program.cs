// <copyright file="Program.cs" company="Emilio J Roldán">
// Copyright (c) Emilio J Roldán. All rights reserved.
// </copyright>

namespace SonarQubeReporter
{
    using Microsoft.EntityFrameworkCore;
    using SonarQubeReporter;
    using SonarQubeReporter.Controllers;
    using SonarQubeReporter.Extensions;
    using SonarQubeReporter.Services;

    public class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// <param name="args">System parameters.</param>
        /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();
            builder.Services.AddDatabaseContexts(builder.Configuration);
            builder.Services.AddScoped<IProjectService, ProjectService>();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            var logger = app.Services.GetRequiredService<ILogger<Program>>();

            logger.LogInformation("Environment: {Environment}", app.Environment.EnvironmentName);

            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();
            app.MapControllers();

            // Configure the HTTP request pipeline.
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "MariaDB Web API V1");
            });

            app.MapGet("/", () => Results.Ok(new
            {
                message = "SonarQubeReporter API is running.",
                endpoints = new[]
                {
                    "/api/projects",
                },
            }));

            await app.InitializeDatabaseAsync();
            await app.RunAsync();
        }
    }
}
