// <copyright file="ProjectService.cs" company="Emilio J Roldán">
// Copyright (c) Emilio J Roldán. All rights reserved.
// </copyright>

namespace SonarQubeReporter.Services;

using Microsoft.EntityFrameworkCore;
using SonarQubeReporter.Contexts;
using SonarQubeReporter.DataModel;

public class ProjectService : IProjectService
{
    private readonly ApplicationDbContext dbContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProjectService"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public ProjectService(ApplicationDbContext context)
    {
        this.dbContext = context;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Project>> GetAllProjectsAsync()
    {
        return await this.dbContext.Projects.ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<Project?> GetProjectByKeyAsync(string key)
    {
        return await this.dbContext.Projects.FindAsync(key);
    }

    /// <inheritdoc/>
    public async Task<Project> CreateProjectAsync(Project project)
    {
        this.dbContext.Projects.Add(project);
        await this.dbContext.SaveChangesAsync();
        return project;
    }

    /// <inheritdoc/>
    public async Task<Project> UpdateProjectAsync(string key, Project project)
    {
        if (key != project.Key)
        {
            throw new ArgumentException("Project key mismatch");
        }

        this.dbContext.Entry(project).State = EntityState.Modified;

        try
        {
            await this.dbContext.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await this.ProjectExistsAsync(key))
            {
                throw new InvalidOperationException($"Project with key '{key}' not found");
            }

            throw;
        }

        return project;
    }

    public async Task<bool> DeleteProjectAsync(string key)
    {
        var project = await this.dbContext.Projects.FindAsync(key);
        if (project == null)
        {
            return false;
        }

        this.dbContext.Projects.Remove(project);
        await this.dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ProjectExistsAsync(string key)
    {
        return await this.dbContext.Projects.AnyAsync(e => e.Key == key);
    }
}
