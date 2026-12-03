using Microsoft.AspNetCore.Mvc;
using portfolio.Data;

namespace portfolio.Controllers;

/// <summary>VIEWER side: read-only courses.</summary>
public class CoursesController : Controller
{
    private readonly ICourseRepository _courses;
    private readonly IProjectRepository _projects;
    public CoursesController(ICourseRepository courses, IProjectRepository projects) { _courses = courses; _projects = projects; }

    public async Task<IActionResult> Index() => View(await _courses.GetAllAsync());

    public async Task<IActionResult> Details(int id)
    {
        var course = await _courses.GetByIdAsync(id);
        if (course == null) return NotFound();
        ViewBag.Projects = await _projects.GetByCourseAsync(id);
        return View(course);
    }
}
