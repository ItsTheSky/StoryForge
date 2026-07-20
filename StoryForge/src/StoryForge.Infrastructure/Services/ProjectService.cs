using Microsoft.EntityFrameworkCore;
using StoryForge.Application.DTOs;
using StoryForge.Application.Services;
using StoryForge.Domain.Entities;

namespace StoryForge.Infrastructure.Services;

public class ProjectService : IProjectService
{
    private readonly Data.AppDbContext _db;

    public ProjectService(Data.AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProjectDto>> GetProjectsForUserAsync(Guid userId)
    {
        return await _db.Projects
            .Where(p => p.OwnerId == userId)
            .OrderByDescending(p => p.UpdatedAt)
            .Select(p => Map(p))
            .ToListAsync();
    }

    public async Task<ProjectDto?> GetProjectAsync(Guid projectId, Guid userId)
    {
        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId && p.OwnerId == userId);
        return project is null ? null : Map(project);
    }

    public async Task<ProjectDto> CreateProjectAsync(Guid userId, string name, string? description)
    {
        var project = new Project
        {
            Id = Guid.NewGuid(),
            OwnerId = userId,
            Name = name.Trim(),
            Description = description?.Trim(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync();
        return Map(project);
    }

    public async Task<ProjectDto> UpdateProjectAsync(Guid projectId, Guid userId, string name, string? description)
    {
        var project = await GetRequired(projectId, userId);
        project.Name = name.Trim();
        project.Description = description?.Trim();
        project.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Map(project);
    }

    public async Task DeleteProjectAsync(Guid projectId, Guid userId)
    {
        var project = await GetRequired(projectId, userId);
        _db.Projects.Remove(project);
        await _db.SaveChangesAsync();
    }

    private async Task<Project> GetRequired(Guid projectId, Guid userId)
    {
        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId && p.OwnerId == userId);
        if (project is null)
            throw new UnauthorizedAccessException("Project not found or access denied.");
        return project;
    }

    private static ProjectDto Map(Project p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        CreatedAt = p.CreatedAt,
        UpdatedAt = p.UpdatedAt
    };
}