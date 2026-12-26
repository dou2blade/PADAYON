using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class StudentCourseRecord
{
    public int Id { get; set; }

    [Required]
    public string StudentId { get; set; } = string.Empty;

    public AppUser Student { get; set; } = null!;

    [Required, StringLength(20)]
    public string CourseCode { get; set; } = string.Empty;

    public bool Passed { get; set; }

    public bool Failed { get; set; }

    public bool Enrolled { get; set; }

    [StringLength(10)]
    public string ProgramCode { get; set; } = string.Empty;

    [StringLength(100)]
    public string CourseName { get; set; } = string.Empty;

    public int Year { get; set; }

    [StringLength(30)]
    public string Semester { get; set; } = string.Empty;

    [StringLength(3)]
    public string Type { get; set; } = "LEC";

    public int Units { get; set; }

    [StringLength(100)]
    public string Prerequisite { get; set; } = "None";
}
