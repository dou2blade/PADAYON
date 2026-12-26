using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PADAYON.Models;

[Table("StudentEnrollmentConfirmations")]
public class StudentEnrollmentConfirmation
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(450)]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string AcademicYear { get; set; } = string.Empty;

    [Required]
    [StringLength(450)]
    public string Semester { get; set; } = string.Empty;

    public bool IsConfirmed { get; set; }
}