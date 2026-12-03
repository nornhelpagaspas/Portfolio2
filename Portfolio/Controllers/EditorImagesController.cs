using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using portfolio.Data;
using portfolio.Models;

namespace portfolio.Controllers;

[Authorize]
public class EditorImagesController : Controller
{
    private readonly IProjectImageRepository _images;
    private readonly IProjectRepository _projects;
    public EditorImagesController(IProjectImageRepository images, IProjectRepository projects) { _images = images; _projects = projects; }

    /// <summary>All images of one project. Route: /Editor/Images?projectId=3</summary>
    public async Task<IActionResult> Index(int projectId)
    {
        var project = await _projects.GetByIdAsync(projectId);
        if (project == null) return NotFound();
        ViewBag.Project = project;
        return View(await _images.GetByProjectAsync(projectId));
    }

    [HttpGet]
    public async Task<IActionResult> Create(int projectId)
    {
        var project = await _projects.GetByIdAsync(projectId);
        if (project == null) return NotFound();
        return View(new ProjectImage { ProjectId = projectId, ProjectTitle = project.Title });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProjectImage img)
    {
        if (!ModelState.IsValid) return View(img);
        try
        {
            await _images.AddAsync(img);
            TempData["Success"] = "Image added.";
            return RedirectToAction(nameof(Index), new { projectId = img.ProjectId });
        }
        catch (PostgresException ex)   // 23505 same URL twice, 23503 project missing, 23514 bad URL
        {
            ModelState.AddModelError("ImageUrl", DbErrors.Describe(ex));
            return View(img);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var img = await _images.GetByIdAsync(id);
        return img == null ? NotFound() : View(img);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProjectImage img)
    {
        if (id != img.Id) return NotFound();
        if (!ModelState.IsValid) return View(img);
        try
        {
            if (!await _images.UpdateAsync(img)) return NotFound();
            TempData["Success"] = "Image updated.";
            return RedirectToAction(nameof(Index), new { projectId = img.ProjectId });
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError("ImageUrl", DbErrors.Describe(ex));
            return View(img);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var img = await _images.GetByIdAsync(id);
        return img == null ? NotFound() : View(img);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var img = await _images.GetByIdAsync(id);
        if (img == null) return NotFound();
        try
        {
            await _images.DeleteAsync(id);
            TempData["Success"] = "Image deleted.";
            return RedirectToAction(nameof(Index), new { projectId = img.ProjectId });
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError("", DbErrors.Describe(ex));
            return View("Delete", img);
        }
    }
}
