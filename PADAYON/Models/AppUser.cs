using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace PADAYON.Models;

public class AppUser : IdentityUser
{
    [Required, StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [StringLength(100)]
    public string MiddleName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [StringLength(100)]
    public string Campus { get; set; } = string.Empty;

    [StringLength(20)]
    public string? College { get; set; }

    [StringLength(30)]
    public string? StudentNumber { get; set; }

    [StringLength(10)]
    public string? ProgramCode { get; set; }

    [StringLength(20)]
    public string? YearLevel { get; set; }

    [StringLength(10)]
    public string? Block { get; set; }

    public DateOnly? StartDate { get; set; }

    [StringLength(200)]
    public string? AcademicStatus { get; set; }

    [StringLength(100)]
    public string? HonorsStanding { get; set; }

    public bool IsTransferee { get; set; }

    public bool EnrollmentConfirmed { get; set; }

    [StringLength(30)]
    public string? EmployeeId { get; set; }

    [StringLength(150)]
    public string? Department { get; set; }

    public ICollection<StudentCourseRecord> CourseRecords { get; set; } = new List<StudentCourseRecord>();
}
