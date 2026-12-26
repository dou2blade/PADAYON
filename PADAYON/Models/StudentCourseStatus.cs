using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class StudentCourseStatus
{
    [Required]
    [StringLength(450)]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string ProgramCode { get; set; } = string.Empty;

    [Required]
    [StringLength(40)]
    public string CourseCode { get; set; } = string.Empty;

    [Required]
    public string Status { get; set; } = string.Empty;

    [StringLength(200)]
    public string? CourseTitle { get; set; }

    public int? Units { get; set; }

    [StringLength(20)]
    public string? Type { get; set; }

    public int? Year { get; set; }

    [StringLength(40)]
    public string? Semester { get; set; }
}
