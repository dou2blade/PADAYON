using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class StudentCourseStatus
{
    [Required]
    [MaxLength(15)]
    [RegularExpression(
        @"^\d{4}-\d{5}-[A-Z]{2}-\d$",
        ErrorMessage = "Student ID must follow the format YYYY-XXXXX-MN-0."
    )]
    public string StudentID { get; set; } = string.Empty;

    [Required]
    public string ProgramCode { get; set; } = string.Empty;

    [Required]
    public string CourseCode { get; set; } = string.Empty;

    [Required]
    [RegularExpression(
        "^(Passed|Failed|Taking)$",
        ErrorMessage = "Status must be Passed, Failed, or Taking."
    )]
    public string Status { get; set; } = string.Empty;
}
