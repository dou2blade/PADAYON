using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PADAYON.Models;

[Table("Enrollments")]
public class Enrollment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int EnrollmentID { get; set; }

    [Required]
    public int OfferingID { get; set; }

    [Required]
    [StringLength(450)]
    public string UserId { get; set; } = string.Empty;
}