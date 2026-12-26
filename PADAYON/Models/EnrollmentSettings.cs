using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PADAYON.Models;

[Table("EnrollmentSettings")]
public class EnrollmentSettings
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(450)]
    public string CurrentSemester { get; set; } = "1st Semester";

    [Required]
    [StringLength(20)]
    public string CurrentSchoolYear { get; set; } = "2026-2027";

    public bool EnrollmentOpen { get; set; } = false;
}