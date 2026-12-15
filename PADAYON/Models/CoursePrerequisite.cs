using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class CoursePrerequisite
{
    [Required]
    public string ProgramCode { get; set; } = string.Empty;

    [Required]
    public string CourseCode { get; set; } = string.Empty;

    [Required]
    public string PrerequisiteProgramCode { get; set; } = string.Empty;

    [Required]
    public string PrerequisiteCourseCode { get; set; } = string.Empty;
}
