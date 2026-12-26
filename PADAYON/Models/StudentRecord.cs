using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class StudentRecord
{
    [Required]
    [StringLength(450)]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string StudentNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [StringLength(100)]
    public string? MiddleName { get; set; }

    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string ProgramCode { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string YearLevel { get; set; } = string.Empty;

    [StringLength(50)]
    public string? AcademicStatus { get; set; }
}
