using System.ComponentModel.DataAnnotations;

namespace PADAYON.ViewModels;

public class UpdateStudentRecordRequest
{
    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [StringLength(100)]
    public string? MiddleName { get; set; }

    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(BSCS|BSIT)$")]
    public string ProgramCode { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string YearLevel { get; set; } = string.Empty;

    [StringLength(50)]
    public string? AcademicStatus { get; set; }
}