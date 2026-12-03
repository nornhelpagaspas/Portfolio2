using System.ComponentModel.DataAnnotations;
using portfolio.Validation;

namespace portfolio.Models;

public class Course
{
    public int Id { get; set; }

    [Required(ErrorMessage = "The course code is required.")]
    [StringLength(12, ErrorMessage = "The code can have at most 12 characters.")]
    [RegularExpression(Patterns.CourseCode, ErrorMessage = "Use capital letters then numbers, e.g. IT101, CS 201 or DBMWEB1.")]
    [Display(Name = "Course code")]
    public string Code { get; set; } = "";

    [Required(ErrorMessage = "The title is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "The title must be 3 to 100 characters.")]
    public string Title { get; set; } = "";

    [StringLength(2000, ErrorMessage = "The description can have at most 2000 characters.")]
    public string? Description { get; set; }

    [Range(1, 6, ErrorMessage = "Units must be from 1 to 6.")]
    public int Units { get; set; } = 3;

    [Range(1, 4, ErrorMessage = "Year level must be from 1 to 4.")]
    [Display(Name = "Year level")]
    public int YearLevel { get; set; } = 1;

    public DateTime CreatedAt { get; set; }
    public int ProjectCount { get; set; }   // calculated by the query (derived attribute, not stored)
}
