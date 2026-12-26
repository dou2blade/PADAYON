using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class Course
{
    [Required]
    [StringLength(20)]
    public string ProgramCode { get; set; } = string.Empty;

    [Required]
    [StringLength(40)]
    public string CourseCode { get; set; } = string.Empty;

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Range(0, 5)]
    public int Units { get; set; }

    [Required]
    [StringLength(20)]
    public string Type { get; set; } = "LEC";

    [Required]
    [Range(1, 4)]
    public int Year { get; set; }

    [Required]
    [StringLength(40)]
    public string Semester { get; set; } = string.Empty;
}
