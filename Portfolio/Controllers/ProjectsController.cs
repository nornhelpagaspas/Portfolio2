using Microsoft.AspNetCore.Mvc;
using portfolio.Data;
using portfolio.ViewModels;

namespace portfolio.Controllers;

/// <summary>VIEWER side: read-only projects, with a search box.</summary>
public class ProjectsController : Controller
{
    private readonly IProjectRepository _projects;
    private readonly IProjectImageRepository _images;
    public ProjectsController(IProjectRepository projects, IProjectImageRepository images) { _projects = projects; _images = images; }

    public async Task<IActionResult> Index(string? q)
    {
        ViewBag.Query = q;
        return View(await _projects.GetAllAsync(q));
    }

    public async Task<IActionResult> Details(int id)
    {
        var project = await _projects.GetByIdAsync(id);
        if (project == null) return NotFound();
        return View(new ProjectDetailsViewModel { Project = project, Images = await _images.GetByProjectAsync(id) });
    }
}
