using System.ComponentModel.DataAnnotations;

namespace PADAYON.ViewModels;

public class CourseMapRequest
{
    [Required]
    [StringLength(10)]
    public string ProgramCode { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string CourseCode { get; set; } = string.Empty;

    [StringLength(20)]
    public string? OriginalCourseCode { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Range(0, 5)]
    public int Units { get; set; }

    [Required]
    [RegularExpression("^(LEC|LAB)$")]
    public string Type { get; set; } = "LEC";

    [Range(1, 4)]
    public int Year { get; set; }

    [Required]
    public string Semester { get; set; } = string.Empty;

    public List<string> Prerequisites { get; set; } = new();
}