using Microsoft.AspNetCore.Mvc;
using Portfolio.Services;

namespace Portfolio.Controllers;

[Route("projects")]
public class ProjectsController(IProjectService projects) : Controller
{
    [HttpGet("")]
    public IActionResult Index() => Redirect("/#proyectos");

    [HttpGet("{slug}")]
    public IActionResult Details(string slug)
    {
        var project = projects.GetBySlug(slug);
        return project?.Case is null ? NotFound() : View(project);
    }
}
