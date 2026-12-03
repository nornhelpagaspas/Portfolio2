using Microsoft.AspNetCore.Mvc;
using portfolio.Data;

namespace portfolio.Controllers;

public class HomeController : Controller
{
    private readonly IProjectRepository _projects;
    private readonly ICourseRepository _courses;
    public HomeController(IProjectRepository projects, ICourseRepository courses) { _projects = projects; _courses = courses; }

    public async Task<IActionResult> Index()
    {
        ViewBag.CourseCount = (await _courses.GetAllAsync()).Count;
        var projects = await _projects.GetAllAsync();
        ViewBag.ProjectCount = projects.Count;
        return View(projects.Take(6).ToList());
    }

    public IActionResult Error() => View();

    public IActionResult Status(int code)
    {
        ViewBag.Code = code;
        return View();
    }
}
