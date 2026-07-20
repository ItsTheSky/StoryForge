using StoryForge.Application.DTOs;

namespace StoryForge.Application.Services;

public interface IProjectService
{
    Task<List<ProjectDto>> GetProjectsForUserAsync(Guid userId);
    Task<ProjectDto?> GetProjectAsync(Guid projectId, Guid userId);
    Task<ProjectDto> CreateProjectAsync(Guid userId, string name, string? description);
    Task<ProjectDto> UpdateProjectAsync(Guid projectId, Guid userId, string name, string? description);
    Task DeleteProjectAsync(Guid projectId, Guid userId);
}