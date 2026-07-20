using Microsoft.EntityFrameworkCore;
using NSubstitute;
using StoryForge.Application.Services;
using StoryForge.Infrastructure.Data;
using StoryForge.Infrastructure.Identity;
using StoryForge.Infrastructure.Services;

namespace StoryForge.Application.Tests;

public class ProjectServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly ProjectService _service;
    private readonly Guid _ownerId = Guid.NewGuid();
    private readonly Guid _otherUserId = Guid.NewGuid();

    public ProjectServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;

        _db = new AppDbContext(options);
        _db.Database.OpenConnection();
        _db.Database.EnsureCreated();
        _service = new ProjectService(_db);
    }

    public void Dispose()
    {
        _db.Database.CloseConnection();
        _db.Dispose();
    }

    [Fact]
    public async Task CreateProject_ReturnsProjectDto()
    {
        var project = await _service.CreateProjectAsync(_ownerId, "My World", "A test world");

        Assert.NotNull(project);
        Assert.Equal("My World", project.Name);
        Assert.Equal("A test world", project.Description);
        Assert.NotEqual(Guid.Empty, project.Id);
    }

    [Fact]
    public async Task GetProjectsForUser_ReturnsOnlyOwnedProjects()
    {
        await _service.CreateProjectAsync(_ownerId, "Project A", null);
        await _service.CreateProjectAsync(_ownerId, "Project B", null);
        await _service.CreateProjectAsync(_otherUserId, "Other Project", null);

        var projects = await _service.GetProjectsForUserAsync(_ownerId);

        Assert.Equal(2, projects.Count);
        Assert.All(projects, p => Assert.DoesNotContain("Other", p.Name));
    }

    [Fact]
    public async Task GetProjectAsync_WrongUser_ReturnsNull()
    {
        var project = await _service.CreateProjectAsync(_ownerId, "Secret", null);

        var result = await _service.GetProjectAsync(project.Id, _otherUserId);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetProjectAsync_CorrectUser_ReturnsProject()
    {
        var project = await _service.CreateProjectAsync(_ownerId, "My Project", null);

        var result = await _service.GetProjectAsync(project.Id, _ownerId);

        Assert.NotNull(result);
        Assert.Equal(project.Id, result.Id);
    }

    [Fact]
    public async Task UpdateProject_WrongUser_Throws()
    {
        var project = await _service.CreateProjectAsync(_ownerId, "Original", null);

        var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _service.UpdateProjectAsync(project.Id, _otherUserId, "Hacked", null));

        Assert.Contains("not found", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task UpdateProject_Success()
    {
        var project = await _service.CreateProjectAsync(_ownerId, "Original", "Desc");

        var updated = await _service.UpdateProjectAsync(project.Id, _ownerId, "Renamed", "New Desc");

        Assert.Equal("Renamed", updated.Name);
        Assert.Equal("New Desc", updated.Description);
    }

    [Fact]
    public async Task DeleteProject_WrongUser_Throws()
    {
        var project = await _service.CreateProjectAsync(_ownerId, "ToDelete", null);

        var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _service.DeleteProjectAsync(project.Id, _otherUserId));

        Assert.Contains("not found", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task DeleteProject_Success()
    {
        var project = await _service.CreateProjectAsync(_ownerId, "DeleteMe", null);

        await _service.DeleteProjectAsync(project.Id, _ownerId);

        var result = await _service.GetProjectAsync(project.Id, _ownerId);
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateProject_TrimsNameAndDescription()
    {
        var project = await _service.CreateProjectAsync(_ownerId, "  Padded  ", "  Desc  ");

        Assert.Equal("Padded", project.Name);
        Assert.Equal("Desc", project.Description);
    }
}