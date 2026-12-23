using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class Enrollment
{
    [Key]
    public int EnrollmentID { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public int OfferingID { get; set; }
}
