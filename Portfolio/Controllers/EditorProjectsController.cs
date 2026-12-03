using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Npgsql;
using portfolio.Data;
using portfolio.Models;
using portfolio.Validation;
using portfolio.ViewModels;

namespace portfolio.Controllers;

[Authorize]
public class EditorProjectsController : Controller
{
    private readonly IProjectRepository _projects;
    private readonly ICourseRepository _courses;
    private readonly IProjectImageRepository _images;

    public EditorProjectsController(IProjectRepository projects, ICourseRepository courses, IProjectImageRepository images)
    { _projects = projects; _courses = courses; _images = images; }

    private async Task FillCoursesAsync(ProjectFormViewModel vm)
        => vm.Courses = (await _courses.GetAllAsync())
            .Select(c => new SelectListItem($"{c.Code} — {c.Title}", c.Id.ToString(), c.Id == vm.CourseId)).ToList();

    public async Task<IActionResult> Index() => View(await _projects.GetAllAsync());

    [HttpGet]
    public async Task<IActionResult> Create(int? courseId)
    {
        var vm = new ProjectFormViewModel { CourseId = courseId ?? 0 };
        await FillCoursesAsync(vm);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProjectFormViewModel vm)
    {
        var urls = ImageUrlParser.Parse(vm.ImageUrls, ModelState, nameof(vm.ImageUrls));   // Regex.IsMatch, line by line
        if (!ModelState.IsValid) { await FillCoursesAsync(vm); return View(vm); }
        try
        {
            await _projects.AddAsync(vm.ToProject(), urls);       // project + images: ONE transaction
            TempData["Success"] = $"Project “{vm.Title}” added with {urls.Count} image(s).";
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError(DbErrors.FieldFor(ex), DbErrors.Describe(ex));
            await FillCoursesAsync(vm);
            return View(vm);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var p = await _projects.GetByIdAsync(id);
        if (p == null) return NotFound();
        var imgs = await _images.GetByProjectAsync(id);
        var vm = new ProjectFormViewModel
        {
            Id = p.Id, CourseId = p.CourseId, Title = p.Title, Description = p.Description, TechStack = p.TechStack,
            VideoUrl = p.VideoUrl, CompletedOn = p.CompletedOn, ImageUrls = string.Join("\n", imgs.Select(i => i.ImageUrl))
        };
        await FillCoursesAsync(vm);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProjectFormViewModel vm)
    {
        if (id != vm.Id) return NotFound();
        var urls = ImageUrlParser.Parse(vm.ImageUrls, ModelState, nameof(vm.ImageUrls));
        if (!ModelState.IsValid) { await FillCoursesAsync(vm); return View(vm); }
        try
        {
            if (!await _projects.UpdateAsync(vm.ToProject(), urls)) return NotFound();   // ONE transaction
            TempData["Success"] = $"Project “{vm.Title}” updated.";
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError(DbErrors.FieldFor(ex), DbErrors.Describe(ex));
            await FillCoursesAsync(vm);
            return View(vm);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _projects.GetByIdAsync(id);
        return p == null ? NotFound() : View(p);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            if (!await _projects.DeleteAsync(id)) return NotFound();
            TempData["Success"] = "Project deleted (its images went with it).";
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError("", DbErrors.Describe(ex));
            var p = await _projects.GetByIdAsync(id);
            return p == null ? NotFound() : View("Delete", p);
        }
    }
}
