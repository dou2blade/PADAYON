using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class CoursePrerequisite
{
    [Required]
    [StringLength(20)]
    public string ProgramCode { get; set; } = string.Empty;

    [Required]
    [StringLength(40)]
    public string CourseCode { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string PrerequisiteProgramCode { get; set; } = string.Empty;

    [Required]
    [StringLength(40)]
    public string PrerequisiteCourseCode { get; set; } = string.Empty;
}
