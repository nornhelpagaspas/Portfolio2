using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using portfolio.Data;
using portfolio.Models;

namespace portfolio.Controllers;

[Authorize]
public class EditorCoursesController : Controller
{
    private readonly ICourseRepository _courses;
    public EditorCoursesController(ICourseRepository courses) => _courses = courses;

    public async Task<IActionResult> Index() => View(await _courses.GetAllAsync());

    [HttpGet] public IActionResult Create() => View(new Course());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Course course)
    {
        if (!ModelState.IsValid) return View(course);
        try
        {
            await _courses.AddAsync(course);
            TempData["Success"] = $"Course {course.Code} added.";
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError(DbErrors.FieldFor(ex), DbErrors.Describe(ex));   // 23505, 23514 ...
            return View(course);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var course = await _courses.GetByIdAsync(id);
        return course == null ? NotFound() : View(course);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Course course)
    {
        if (id != course.Id) return NotFound();
        if (!ModelState.IsValid) return View(course);
        try
        {
            if (!await _courses.UpdateAsync(course)) return NotFound();
            TempData["Success"] = $"Course {course.Code} updated.";
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError(DbErrors.FieldFor(ex), DbErrors.Describe(ex));
            return View(course);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var course = await _courses.GetByIdAsync(id);
        return course == null ? NotFound() : View(course);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            if (!await _courses.DeleteAsync(id)) return NotFound();
            TempData["Success"] = "Course deleted.";
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)   // 23503: the course still has projects
        {
            ModelState.AddModelError("", DbErrors.Describe(ex));
            var course = await _courses.GetByIdAsync(id);
            return course == null ? NotFound() : View("Delete", course);
        }
    }
}
