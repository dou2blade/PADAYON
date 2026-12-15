using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class UserProfile
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    [MaxLength(50)] public string LastName { get; set; } = string.Empty;
    [MaxLength(50)] public string FirstName { get; set; } = string.Empty;
    [MaxLength(50)] public string? MiddleName { get; set; }

    // Students
    [MaxLength(20)] public string? StudentNumber { get; set; }
    [MaxLength(100)] public string? Campus { get; set; }
    [MaxLength(100)] public string? College { get; set; }
    [MaxLength(20)] public string? Program { get; set; }
    [MaxLength(30)] public string? YearLevel { get; set; }

    // Registrar and Admin
    [MaxLength(20)] public string? EmployeeNumber { get; set; }

    // Stored as +639XXXXXXXXX
    [MaxLength(13)] public string? PhoneNumber { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool IsComplete(bool isStaff)
    {
        if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
            return false;

        if (isStaff)
            return !string.IsNullOrWhiteSpace(EmployeeNumber);

        return !string.IsNullOrWhiteSpace(StudentNumber)
            && !string.IsNullOrWhiteSpace(Campus)
            && !string.IsNullOrWhiteSpace(College)
            && !string.IsNullOrWhiteSpace(Program)
            && !string.IsNullOrWhiteSpace(YearLevel);
    }
}