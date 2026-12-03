namespace portfolio.Models;

public class Project
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string? TechStack { get; set; }
    public string? VideoUrl { get; set; }
    public DateOnly? CompletedOn { get; set; }
    public DateTime CreatedAt { get; set; }

    // joined / calculated for display
    public string CourseCode { get; set; } = "";
    public string CourseTitle { get; set; } = "";
    public string? CoverUrl { get; set; }
}
