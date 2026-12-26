using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using PADAYON.Data;
using PADAYON.Models;

namespace PADAYON.Services;

public sealed class PortalService(PadayonContext context, UserManager<AppUser> userManager) : IPortalService
{
    public async Task<ProfileResponse?> GetProfileAsync(string userId, CancellationToken cancellationToken)
    {
        var user = await context.Users.AsNoTracking()
            .FirstOrDefaultAsync(candidate => candidate.Id == userId, cancellationToken);
        return user is null ? null : await ToProfileAsync(user);
    }

    public async Task<StudentDashboardResponse?> GetDashboardAsync(string studentId, CancellationToken cancellationToken)
    {
        var student = await FindStudentAsync(studentId, cancellationToken);
        if (student is null)
        {
            return null;
        }

        var profile = await ToProfileAsync(student);
        var courses = await GetStudentCoursesAsync(student, cancellationToken);
        var term = await GetTermAsync(cancellationToken);
        var announcements = await context.Announcements.AsNoTracking()
            .Where(announcement => !announcement.Archived)
            .OrderByDescending(announcement => announcement.PublishedAt)
            .Select(announcement => new AnnouncementResponse(
                announcement.Id, announcement.Title, announcement.Body, announcement.PublishedAt, announcement.Archived))
            .ToListAsync(cancellationToken);

        return new StudentDashboardResponse(
            profile, term, ProgramFullName(student.ProgramCode), courses, announcements);
    }

    public async Task<EnrollmentPageResponse?> GetEnrollmentAsync(string studentId, CancellationToken cancellationToken)
    {
        var student = await FindStudentAsync(studentId, cancellationToken);
        return student is null
            ? null
            : new EnrollmentPageResponse(
                await GetTermAsync(cancellationToken),
                student.EnrollmentConfirmed,
                await GetStudentCoursesAsync(student, cancellationToken));
    }

    public async Task<SubjectsPageResponse?> GetSubjectsAsync(string studentId, CancellationToken cancellationToken)
    {
        var student = await FindStudentAsync(studentId, cancellationToken);
        return student is null
            ? null
            : new SubjectsPageResponse(
                await ToProfileAsync(student),
                await GetStudentCoursesAsync(student, cancellationToken));
    }

    public async Task<bool> SetEnrollmentAsync(
        string studentId, EnrollmentToggleRequest request, CancellationToken cancellationToken)
    {
        var student = await FindStudentAsync(studentId, cancellationToken);
        var term = await context.AcademicTerms.SingleAsync(item => item.Id == 1, cancellationToken);
        if (student is null || !term.EnrollmentOpen || student.EnrollmentConfirmed)
        {
            return false;
        }

        var code = NormalizeCode(request.CourseCode);
        var course = await context.Courses.AsNoTracking().FirstOrDefaultAsync(
            item => item.ProgramCode == student.ProgramCode && item.Code == code,
            cancellationToken);
        if (course is null)
        {
            return false;
        }

        var records = await context.StudentCourseRecords
            .Where(record => record.StudentId == studentId)
            .ToListAsync(cancellationToken);
        var record = records.FirstOrDefault(item => item.CourseCode == code);

        if (request.Enroll)
        {
            var status = Evaluate(student, course, records);
            if (status.Status != "ELIGIBLE" && status.Status != "TAKING")
            {
                return false;
            }

            record ??= CreateCourseRecord(studentId, course);
            record.Enrolled = true;
            if (record.Id == 0)
            {
                context.StudentCourseRecords.Add(record);
            }
        }
        else if (record is not null)
        {
            record.Enrolled = false;
            RemoveEmptyRecord(record);
        }

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ConfirmEnrollmentAsync(string studentId, CancellationToken cancellationToken)
    {
        var student = await FindStudentAsync(studentId, cancellationToken);
        var term = await context.AcademicTerms.SingleAsync(item => item.Id == 1, cancellationToken);
        if (student is null || !term.EnrollmentOpen || student.EnrollmentConfirmed)
        {
            return false;
        }

        student.EnrollmentConfirmed = true;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<TermResponse> GetTermAsync(CancellationToken cancellationToken)
    {
        var term = await context.AcademicTerms.AsNoTracking()
            .SingleAsync(item => item.Id == 1, cancellationToken);
        return ToTermResponse(term);
    }

    public async Task<TermResponse> UpdateTermAsync(TermUpdateRequest request, CancellationToken cancellationToken)
    {
        var term = await context.AcademicTerms.SingleAsync(item => item.Id == 1, cancellationToken);
        term.Semester = request.Semester.Trim();
        term.SchoolYear = request.SchoolYear.Trim();
        await context.SaveChangesAsync(cancellationToken);
        return ToTermResponse(term);
    }

    public async Task<TermResponse> SetEnrollmentOpenAsync(bool isOpen, CancellationToken cancellationToken)
    {
        var term = await context.AcademicTerms.SingleAsync(item => item.Id == 1, cancellationToken);
        term.EnrollmentOpen = isOpen;
        if (isOpen)
        {
            var students = await context.Users
                .Where(user => user.StudentNumber != null && user.EnrollmentConfirmed)
                .ToListAsync(cancellationToken);
            students.ForEach(student => student.EnrollmentConfirmed = false);
        }

        await context.SaveChangesAsync(cancellationToken);
        return ToTermResponse(term);
    }

    public async Task<IReadOnlyList<ProfileResponse>> SearchStudentsAsync(
        string query, CancellationToken cancellationToken)
    {
        var normalizedQuery = query.Trim();
        var students = await context.Users.AsNoTracking()
            .Where(user => user.StudentNumber != null &&
                (user.StudentNumber.Contains(normalizedQuery) ||
                 user.FirstName.Contains(normalizedQuery) ||
                 user.MiddleName.Contains(normalizedQuery) ||
                 user.LastName.Contains(normalizedQuery) ||
                 user.Email!.Contains(normalizedQuery)))
            .OrderBy(user => user.LastName)
            .ThenBy(user => user.FirstName)
            .Take(25)
            .ToListAsync(cancellationToken);

        return students.Select(user => ToProfileResponse(user, "Student")).ToList();
    }

    public async Task<StudentRecordResponse?> GetStudentRecordAsync(
        string studentId, CancellationToken cancellationToken)
    {
        var student = await FindStudentAsync(studentId, cancellationToken);
        return student is null
            ? null
            : new StudentRecordResponse(
                await ToProfileAsync(student),
                await GetStudentCoursesAsync(student, cancellationToken),
                (await GetTermAsync(cancellationToken)).EnrollmentOpen);
    }

    public async Task<bool> UpdateStudentAsync(
        string studentId, StudentProfileUpdateRequest request, CancellationToken cancellationToken)
    {
        var student = await FindStudentAsync(studentId, cancellationToken);
        if (student is null)
        {
            return false;
        }

        student.FirstName = request.FirstName.Trim();
        student.MiddleName = request.MiddleName.Trim();
        student.LastName = request.LastName.Trim();
        student.ProgramCode = request.ProgramCode.Trim().ToUpperInvariant();
        student.YearLevel = request.YearLevel.Trim();
        student.AcademicStatus = request.AcademicStatus?.Trim();
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> SetStudentCourseTagAsync(
        string studentId, string courseCode, CourseTagRequest request, CancellationToken cancellationToken)
    {
        var student = await FindStudentAsync(studentId, cancellationToken);
        if (student is null)
        {
            return false;
        }

        var normalizedCode = NormalizeCode(courseCode);
        var record = await context.StudentCourseRecords.FirstOrDefaultAsync(
            item => item.StudentId == studentId && item.CourseCode == normalizedCode,
            cancellationToken);
        var course = await context.Courses.AsNoTracking().FirstOrDefaultAsync(
            item => item.ProgramCode == student.ProgramCode && item.Code == normalizedCode,
            cancellationToken);
        if (record is null && course is null)
        {
            return false;
        }

        record ??= CreateCourseRecord(studentId, course!);
        record.Passed = request.Status == "PASSED";
        record.Failed = request.Status == "FAILED";
        if (record.Id == 0)
        {
            context.StudentCourseRecords.Add(record);
        }

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> SetStaffEnrollmentAsync(
        string studentId, string courseCode, bool enroll, CancellationToken cancellationToken)
    {
        var term = await context.AcademicTerms.SingleAsync(item => item.Id == 1, cancellationToken);
        var student = await FindStudentAsync(studentId, cancellationToken);
        if (term.EnrollmentOpen || student is null)
        {
            return false;
        }

        var normalizedCode = NormalizeCode(courseCode);
        var course = await context.Courses.AsNoTracking().FirstOrDefaultAsync(
            item => item.ProgramCode == student.ProgramCode && item.Code == normalizedCode,
            cancellationToken);
        if (course is null)
        {
            return false;
        }

        var record = await context.StudentCourseRecords.FirstOrDefaultAsync(
            item => item.StudentId == studentId && item.CourseCode == normalizedCode,
            cancellationToken);
        record ??= CreateCourseRecord(studentId, course);
        record.Enrolled = enroll;
        if (record.Id == 0 && enroll)
        {
            context.StudentCourseRecords.Add(record);
        }
        else if (record.Id == 0)
        {
            return true;
        }

        RemoveEmptyRecord(record);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> UpdateStaffProfileAsync(
        string userId, StaffProfileUpdateRequest request, CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(candidate => candidate.Id == userId, cancellationToken);
        if (user is null || user.StudentNumber is not null)
        {
            return false;
        }

        user.FirstName = request.FirstName.Trim();
        user.MiddleName = request.MiddleName.Trim();
        user.LastName = request.LastName.Trim();
        user.Campus = request.Campus.Trim();
        user.Department = request.Department.Trim();
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task<AppUser?> FindStudentAsync(string studentId, CancellationToken cancellationToken) =>
        await context.Users.FirstOrDefaultAsync(
            user => user.Id == studentId && user.StudentNumber != null,
            cancellationToken);

    private async Task<IReadOnlyList<CourseStatusResponse>> GetStudentCoursesAsync(
        AppUser student, CancellationToken cancellationToken)
    {
        var courses = await context.Courses.AsNoTracking()
            .Where(course => course.ProgramCode == student.ProgramCode)
            .OrderBy(course => course.Year)
            .ThenBy(course => course.Semester)
            .ThenBy(course => course.Code)
            .ToListAsync(cancellationToken);
        var records = await context.StudentCourseRecords.AsNoTracking()
            .Where(record => record.StudentId == student.Id)
            .ToListAsync(cancellationToken);
        var currentCodes = courses.Select(course => course.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var snapshot in records.Where(record => record.Passed && !currentCodes.Contains(record.CourseCode)))
        {
            courses.Add(new Course
            {
                Id = 0,
                ProgramCode = snapshot.ProgramCode,
                Year = snapshot.Year,
                Semester = snapshot.Semester,
                Type = snapshot.Type,
                Code = snapshot.CourseCode,
                Name = snapshot.CourseName,
                Units = snapshot.Units,
                Prerequisite = snapshot.Prerequisite
            });
        }

        return courses.Select(course =>
        {
            var record = records.FirstOrDefault(item =>
                string.Equals(item.CourseCode, course.Code, StringComparison.OrdinalIgnoreCase));
            var evaluation = Evaluate(student, course, records);
            return new CourseStatusResponse(
                course.Id, course.Code, course.Name, course.Year, course.Semester,
                course.Type, course.Units, course.Prerequisite,
                evaluation.Status,
                record?.Passed == true ? "PASSED" : record?.Failed == true ? "FAILED" : "NONE",
                evaluation.Reason,
                record?.Enrolled == true,
                course.Id == 0);
        }).ToList();
    }

    private static (string Status, string Reason) Evaluate(
        AppUser student, Course course, IReadOnlyCollection<StudentCourseRecord> records)
    {
        var record = records.FirstOrDefault(item =>
            string.Equals(item.CourseCode, course.Code, StringComparison.OrdinalIgnoreCase));
        if (record?.Passed == true)
        {
            return ("PASSED", student.IsTransferee ? "Credited / Passed" : "Subject Passed");
        }

        if (record?.Enrolled == true)
        {
            return ("TAKING", student.EnrollmentConfirmed
                ? "Currently Enrolled (Confirmed)"
                : "Currently Enrolled (Pending Confirmation)");
        }

        var prerequisites = (course.Prerequisite ?? "None")
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Where(value => !string.Equals(value, "None", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        if (prerequisites.Length > 0)
        {
            var failed = prerequisites.Where(prerequisite => records.Any(item =>
                item.Failed && string.Equals(item.CourseCode, prerequisite, StringComparison.OrdinalIgnoreCase))).ToArray();
            if (failed.Length > 0)
            {
                return ("BLOCKED", $"Prerequisite failed: {string.Join(", ", failed)}");
            }

            var missing = prerequisites.Where(prerequisite => !records.Any(item =>
                item.Passed && string.Equals(item.CourseCode, prerequisite, StringComparison.OrdinalIgnoreCase))).ToArray();
            if (missing.Length > 0)
            {
                return ("BLOCKED", $"Prerequisite not yet passed: {string.Join(", ", missing)}");
            }
        }

        if (record?.Failed == true)
        {
            return ("ELIGIBLE", "Failed previously — Eligible to retake");
        }

        return ("ELIGIBLE", prerequisites.Length > 0
            ? $"Prerequisites passed: {string.Join(", ", prerequisites)}"
            : "No prerequisites");
    }

    private static StudentCourseRecord CreateCourseRecord(string studentId, Course course) =>
        new()
        {
            StudentId = studentId,
            CourseCode = course.Code,
            ProgramCode = course.ProgramCode,
            CourseName = course.Name,
            Year = course.Year,
            Semester = course.Semester,
            Type = course.Type,
            Units = course.Units,
            Prerequisite = course.Prerequisite
        };

    private void RemoveEmptyRecord(StudentCourseRecord record)
    {
        if (!record.Passed && !record.Failed && !record.Enrolled)
        {
            context.StudentCourseRecords.Remove(record);
        }
    }

    private async Task<ProfileResponse> ToProfileAsync(AppUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault(value => value != "Student") ?? roles.FirstOrDefault() ?? string.Empty;
        return ToProfileResponse(user, role);
    }

    private static ProfileResponse ToProfileResponse(AppUser user, string role) =>
        new(user.Id, user.Email ?? string.Empty, role, user.FirstName, user.MiddleName, user.LastName,
            user.Campus, user.College, user.StudentNumber, user.ProgramCode, user.YearLevel, user.Block,
            user.StartDate, user.AcademicStatus, user.HonorsStanding, user.IsTransferee,
            user.EnrollmentConfirmed, user.EmployeeId, user.Department);

    private static TermResponse ToTermResponse(AcademicTerm term) =>
        new(term.Semester, term.SchoolYear, term.EnrollmentOpen);

    private static string NormalizeCode(string value) => value.Trim().ToUpperInvariant();

    private static string ProgramFullName(string? programCode) => programCode switch
    {
        "BSIT" => "Bachelor of Science in Information Technology",
        "BSCS" => "Bachelor of Science in Computer Science",
        _ => programCode ?? string.Empty
    };
}
