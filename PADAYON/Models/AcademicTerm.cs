using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class AcademicTerm
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string Semester { get; set; } = "1st Semester";

    [Required, StringLength(20)]
    public string SchoolYear { get; set; } = "2025-2026";

    public bool EnrollmentOpen { get; set; }
}
