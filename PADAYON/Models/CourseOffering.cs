using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class CourseOffering
{
    [Key]
    public int OfferingID { get; set; }

    [Required]
    [StringLength(10)]
    public string ProgramCode { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string CourseCode { get; set; } = string.Empty;

    [Required]
    public string AcademicYear { get; set; } = string.Empty;

    [Required]
    public string Semester { get; set; } = string.Empty;

    [Required]
    public string AvailabilityStatus { get; set; } = "Available";

    public string? UnavailabilityReason { get; set; }
}