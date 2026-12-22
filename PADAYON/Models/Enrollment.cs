using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class Enrollment
{
    [Key]
    public int EnrollmentID { get; set; }

    [Required]
    [MaxLength(15)]
    [RegularExpression(
        @"^\d{4}-\d{5}-[A-Z]{2}-\d$",
        ErrorMessage = "Student ID must follow the format YYYY-XXXXX-MN-0."
    )]
    public string StudentID { get; set; } = string.Empty;

    [Required]
    public int OfferingID { get; set; }
}
