using System.ComponentModel.DataAnnotations;

namespace PADAYON.ViewModels;

public class UpdateStudentCourseStatusRequest
{
    [Required]
    [RegularExpression("^(Passed|Failed)$")]
    public string Status { get; set; } = string.Empty;
}