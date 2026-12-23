using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class StudentCourseStatus
{
    [Required]
    [StringLength(450)]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [StringLength(10)]
    public string ProgramCode { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string CourseCode { get; set; } = string.Empty;

    [Required]
    [RegularExpression(
        "^(Passed|Failed|Taking)$",
        ErrorMessage = "Status must be Passed, Failed, or Taking."
    )]
    public string Status { get; set; } = string.Empty;
}
