using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

/// <summary>Describes the current academic term and enrollment state.</summary>
public sealed record TermResponse(string Semester, string SchoolYear, bool EnrollmentOpen);

/// <summary>Represents the signed-in user or a student record.</summary>
public sealed record ProfileResponse(
    string Id,
    string Email,
    string Role,
    string FirstName,
    string MiddleName,
    string LastName,
    string Campus,
    string? College,
    string? StudentNumber,
    string? ProgramCode,
    string? YearLevel,
    string? Block,
    DateOnly? StartDate,
    string? AcademicStatus,
    string? HonorsStanding,
    bool IsTransferee,
    bool EnrollmentConfirmed,
    string? EmployeeId,
    string? Department);

/// <summary>Represents a course and its student-specific academic status.</summary>
public sealed record CourseStatusResponse(
    int Id,
    string Code,
    string Name,
    int Year,
    string Semester,
    string Type,
    int Units,
    string Prerequisite,
    string Status,
    string RecordTag,
    string Reason,
    bool IsEnrolled,
    bool RemovedFromProgram);

/// <summary>Represents an announcement displayed in the portal.</summary>
public sealed record AnnouncementResponse(
    int Id,
    string Title,
    string Body,
    DateTimeOffset PublishedAt,
    bool Archived);

/// <summary>Contains all information shown on the student dashboard.</summary>
public sealed record StudentDashboardResponse(
    ProfileResponse Student,
    TermResponse Term,
    string ProgramFullName,
    IReadOnlyList<CourseStatusResponse> Courses,
    IReadOnlyList<AnnouncementResponse> Announcements);

/// <summary>Contains the student's enrollment period and available courses.</summary>
public sealed record EnrollmentPageResponse(
    TermResponse Term,
    bool IsConfirmed,
    IReadOnlyList<CourseStatusResponse> Courses);

/// <summary>Contains the student's profile and course history.</summary>
public sealed record SubjectsPageResponse(
    ProfileResponse Student,
    IReadOnlyList<CourseStatusResponse> Courses);

/// <summary>Contains a student record, course history, and enrollment state.</summary>
public sealed record StudentRecordResponse(
    ProfileResponse Student,
    IReadOnlyList<CourseStatusResponse> Courses,
    bool EnrollmentOpen);

/// <summary>Represents a reply to a support ticket.</summary>
public sealed record TicketReplyResponse(
    int Id,
    string Author,
    string Text,
    DateTimeOffset SentAt);

/// <summary>Represents a support ticket and its reply history.</summary>
public sealed record SupportTicketResponse(
    int Id,
    string Category,
    string Subject,
    string Message,
    string Stage,
    string Status,
    string StudentEmail,
    string StudentName,
    string? StudentNumber,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ResolvedAt,
    IReadOnlyList<TicketReplyResponse> Replies);

/// <summary>Payload for updating the current academic term.</summary>
public sealed record TermUpdateRequest
{
    [Required, StringLength(30)]
    public string Semester { get; init; } = string.Empty;

    [Required, StringLength(20)]
    public string SchoolYear { get; init; } = string.Empty;
}

/// <summary>Payload for adding or dropping a course during enrollment.</summary>
public sealed record EnrollmentToggleRequest
{
    [Required, StringLength(20)]
    public string CourseCode { get; init; } = string.Empty;

    public bool Enroll { get; init; }
}

/// <summary>Payload for a staff member's manual course enrollment override.</summary>
public sealed record CourseEnrollmentRequest
{
    public bool Enroll { get; init; }
}

/// <summary>Payload for opening or closing student enrollment.</summary>
public sealed record EnrollmentOpenRequest
{
    public bool IsOpen { get; init; }
}

/// <summary>Payload for archiving or restoring an announcement.</summary>
public sealed record AnnouncementArchiveRequest
{
    public bool Archived { get; init; }
}

/// <summary>Payload for updating a student's profile details.</summary>
public sealed record StudentProfileUpdateRequest
{
    [Required, StringLength(100)]
    public string FirstName { get; init; } = string.Empty;

    [StringLength(100)]
    public string MiddleName { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; init; } = string.Empty;

    [Required, RegularExpression("^(BSCS|BSIT)$")]
    public string ProgramCode { get; init; } = string.Empty;

    [Required, StringLength(20)]
    public string YearLevel { get; init; } = string.Empty;

    [StringLength(200)]
    public string? AcademicStatus { get; init; }
}

/// <summary>Payload for recording a student's passed or failed course status.</summary>
public sealed record CourseTagRequest
{
    [Required, RegularExpression("^(PASSED|FAILED)$")]
    public string Status { get; init; } = string.Empty;
}

/// <summary>Payload for creating or updating an announcement.</summary>
public sealed record AnnouncementRequest
{
    [Required, StringLength(150)]
    public string Title { get; init; } = string.Empty;

    [Required, StringLength(4000)]
    public string Body { get; init; } = string.Empty;
}

/// <summary>Payload for creating a student support ticket.</summary>
public sealed record SupportTicketRequest
{
    [Required, StringLength(80)]
    public string Category { get; init; } = string.Empty;

    [Required, StringLength(150)]
    public string Subject { get; init; } = string.Empty;

    [Required, StringLength(4000)]
    public string Message { get; init; } = string.Empty;
}

/// <summary>Payload for replying to or escalating a support ticket.</summary>
public sealed record TicketReplyRequest
{
    [Required, StringLength(4000)]
    public string Text { get; init; } = string.Empty;
}

/// <summary>Payload for changing the signed-in user's password.</summary>
public sealed record ChangePasswordRequest
{
    [Required]
    public string CurrentPassword { get; init; } = string.Empty;

    [Required, MinLength(8), StringLength(100)]
    public string NewPassword { get; init; } = string.Empty;
}
