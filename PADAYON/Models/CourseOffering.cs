using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PADAYON.Models;

[Table("CourseOfferings")]
public class CourseOffering
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int OfferingID { get; set; }

    [Required]
    [StringLength(10)]
    public string ProgramCode { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string CourseCode { get; set; } = string.Empty;

    [Required]
    [StringLength(450)]
    public string AcademicYear { get; set; } = string.Empty;

    [Required]
    [StringLength(450)]
    public string Semester { get; set; } = string.Empty;

    [Required]
    public string AvailabilityStatus { get; set; } = "Available";

    public string? UnavailabilityReason { get; set; }
}