using System.ComponentModel.DataAnnotations;
namespace PADAYON.Models;

public class Course
{
    public int Id { get; set; }

    [Required]
    public string ProgramCode { get; set; } = string.Empty;

    [Required]
    public string CourseCode { get; set; } = string.Empty;

    [Required]
    public string TitleName { get; set; } = string.Empty;

    [Required]
    [Range(0, 5, ErrorMessage = "Units must be between 0 and 5.")]
    public int Units { get; set; } = 0;

    [Required]
    public string Classification { get; set; } = string.Empty;

    [Required]
    [Range(0, 7, ErrorMessage = "Term must be between 0 and 7.")]
    public int Term { get; set; } = 0;
}