using System.ComponentModel.DataAnnotations;
namespace PADAYON.Models;

public class Course
{
    public int Id { get; set; }

    [Required]
    public string CourseCode { get; set; } = string.Empty;

    [Required]
    public string TitleName { get; set; } = string.Empty;

    [Required]
    public int Units { get; set; } = 0;

    [Required]
    public string Classification { get; set; } = string.Empty;
}