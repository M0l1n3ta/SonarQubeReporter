// <copyright file="ProjectsController.cs" company="Emilio J Roldán">
// Copyright (c) Emilio J Roldán. All rights reserved.
// </copyright>

namespace SonarQubeReporter.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SonarQubeReporter.DataModel;
using SonarQubeReporter.Services;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly ILogger<ProjectsController> logger;
    private readonly IProjectService projectService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProjectsController"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="projectService">The project service.</param>
    public ProjectsController(ILogger<ProjectsController> logger, IProjectService projectService)
    {
        this.logger = logger;
        this.projectService = projectService;
    }

    /// <summary>
    /// Gets all projects.
    /// </summary>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    [HttpGet]
    public async Task<IEnumerable<Project>> GetProjects()
    {
        return await this.projectService.GetAllProjectsAsync();
    }

    /// <summary>
    /// Gets a project by its key.
    /// </summary>
    /// <param name="key">The key of the project to retrieve.</param>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    [HttpGet("{key}")]
    public async Task<ActionResult<Project>> GetProject(string key)
    {
        var project = await this.projectService.GetProjectByKeyAsync(key);

        if (project == null)
        {
            return this.NotFound();
        }

        return project;
    }

    /// <summary>
    /// Creates a new project.
    /// </summary>
    /// <param name="project">The project to create.</param>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    [HttpPost]
    public async Task<ActionResult<Project>> PostProject(Project project)
    {
        if (project.Key is null)
        {
            return this.BadRequest("key is required");
        }

        await this.projectService.CreateProjectAsync(project);

        return this.CreatedAtAction(nameof(this.GetProject), new { key = project.Key }, project);
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="key">The key of the project to update.</param>
    /// <param name="project">The project data to update.</param>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    [HttpPut("{key}")]
    public async Task<IActionResult> PutProject(string key, Project project)
    {
        if (key != project.Key)
        {
            return this.BadRequest();
        }

        try
        {
            await this.projectService.UpdateProjectAsync(project.Key, project);
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!this.ProjectExists(key))
            {
                return this.NotFound();
            }
            else
            {
                throw;
            }
        }

        return this.NoContent();
    }

    /// <summary>
    /// Deletes a project by its key.
    /// </summary>
    /// <param name="key">The key of the project to delete.</param>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    [HttpDelete("{key}")]
    public async Task<IActionResult> DeleteProject(string key)
    {
        var project = await this.projectService.GetProjectByKeyAsync(key);
        if (project == null)
        {
            return this.NotFound();
        }

        await this.projectService.DeleteProjectAsync(key);

        return this.NoContent();
    }

    private bool ProjectExists(string key)
    {
        return this.projectService.GetProjectByKeyAsync(key) != null;
    }
}
