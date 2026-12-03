using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using portfolio.Models;
using portfolio.Validation;

namespace portfolio.ViewModels;

public class ProjectFormViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a course.")]
    [Display(Name = "Course")]
    public int CourseId { get; set; }

    [Required(ErrorMessage = "The title is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "The title must be 3 to 100 characters.")]
    public string Title { get; set; } = "";

    [StringLength(3000, ErrorMessage = "The description can have at most 3000 characters.")]
    public string? Description { get; set; }

    [StringLength(200, ErrorMessage = "The tech stack can have at most 200 characters.")]
    [Display(Name = "Tech stack")]
    public string? TechStack { get; set; }

    [StringLength(300, ErrorMessage = "The link can have at most 300 characters.")]
    [RegularExpression(Patterns.YouTube, ErrorMessage = "Paste a YouTube link, e.g. https://www.youtube.com/watch?v=XXXXXXXXXXX or https://youtu.be/XXXXXXXXXXX.")]
    [Display(Name = "Video link (YouTube)")]
    public string? VideoUrl { get; set; }

    [Display(Name = "Date completed")]
    public DateOnly? CompletedOn { get; set; }

    [Display(Name = "Image URLs (one per line)")]
    public string? ImageUrls { get; set; }

    public List<SelectListItem> Courses { get; set; } = new();

    public Project ToProject() => new()
    {
        Id = Id, CourseId = CourseId, Title = Title.Trim(), Description = Description,
        TechStack = TechStack, VideoUrl = VideoUrl, CompletedOn = CompletedOn
    };
}

public class ProjectDetailsViewModel
{
    public Project Project { get; set; } = new();
    public List<ProjectImage> Images { get; set; } = new();
}

public class LoginViewModel
{
    [Required(ErrorMessage = "Enter the editor password.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";
    public string? ReturnUrl { get; set; }
}
