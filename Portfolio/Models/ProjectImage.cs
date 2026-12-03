using System.ComponentModel.DataAnnotations;
using portfolio.Validation;

namespace portfolio.Models;

public class ProjectImage
{
    public int Id { get; set; }
    public int ProjectId { get; set; }

    [Required(ErrorMessage = "The image URL is required.")]
    [StringLength(500, ErrorMessage = "The URL can have at most 500 characters.")]
    [RegularExpression(Patterns.ImageUrl, ErrorMessage = "Use a public https:// link ending in .png, .jpg, .gif, .webp or .svg.")]
    [Display(Name = "Image URL")]
    public string ImageUrl { get; set; } = "";

    [Range(0, 999, ErrorMessage = "Order must be from 0 to 999.")]
    [Display(Name = "Order")]
    public int SortOrder { get; set; }

    public string? ProjectTitle { get; set; }
}
