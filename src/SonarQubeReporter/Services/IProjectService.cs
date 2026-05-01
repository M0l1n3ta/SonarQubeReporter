// <copyright file="AppInitializationExtensions.cs" company="Emilio J Roldán">
// Copyright (c) Emilio J Roldán. All rights reserved.
// </copyright>

using SonarQubeReporter.DataModel;

namespace SonarQubeReporter.Services;

public interface IProjectService
{
    /// <summary>
    /// Gets all projects.
    /// </summary>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    Task<IEnumerable<Project>> GetAllProjectsAsync();

    /// <summary>
    /// Gets a project by its key.
    /// </summary>
    /// <param name="key">The key of the project to retrieve.</param>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    Task<Project?> GetProjectByKeyAsync(string key);

    /// <summary>
    /// Creates a new project.
    /// </summary>
    /// <param name="project">The project to create.</param>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    Task<Project> CreateProjectAsync(Project project);

    /// <summary>
    /// Updates an existing project.
    /// </summary>
    /// <param name="key">The key of the project to update.</param>
    /// <param name="project">The project with updated information.</param>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    Task<Project> UpdateProjectAsync(string key, Project project);

    /// <summary>
    /// Deletes a project by its key.
    /// </summary>
    /// <param name="key">The key of the project to delete.</param>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    Task<bool> DeleteProjectAsync(string key);

    /// <summary>
    /// Checks if a project exists by its key.
    /// </summary>
    /// <param name="key">The key of the project to check.</param>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    Task<bool> ProjectExistsAsync(string key);
}
