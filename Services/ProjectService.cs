using System.Text.Json;
using Portfolio.Models;

namespace Portfolio.Services;

public interface IProjectService
{
    IReadOnlyList<Project> GetAll();
    Project? GetFeatured();
    Project? GetBySlug(string slug);
}

public class ProjectService : IProjectService
{
    private readonly IReadOnlyList<Project> _projects;

    public ProjectService(IWebHostEnvironment env, ILogger<ProjectService> logger)
    {
        var path = Path.Combine(env.ContentRootPath, "Data", "projects.json");
        try
        {
            using var stream = File.OpenRead(path);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            _projects = JsonSerializer.Deserialize<List<Project>>(stream, options) ?? [];
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "No se pudo leer {Path}", path);
            _projects = [];
        }
    }

    public IReadOnlyList<Project> GetAll() => _projects;

    public Project? GetFeatured() => _projects.FirstOrDefault(p => p.Featured);

    public Project? GetBySlug(string slug) =>
        _projects.FirstOrDefault(p => p.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));
}
