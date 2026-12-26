using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PADAYON.Data;
using PADAYON.Models;
using PADAYON.ViewModels;

namespace PADAYON.Controllers;

[ApiController]
[Route("api/student-record")]
[Authorize(Roles = "Registrar,Admin")]
public class StudentRecordController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public StudentRecordController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchStudent([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q))
            return BadRequest("Enter a student number or name.");

        q = q.Trim();

        var students = await (
            from record in _context.StudentRecords.AsNoTracking()
            join user in _context.Users.AsNoTracking()
                on record.UserId equals user.Id
            where record.StudentNumber == q
                || (record.FirstName + " " + record.LastName).Contains(q)
                || (record.FirstName + " " + record.MiddleName + " " + record.LastName).Contains(q)
            select new
            {
                record.UserId,
                record.StudentNumber,
                record.FirstName,
                record.MiddleName,
                record.LastName,
                record.ProgramCode,
                record.YearLevel,
                record.AcademicStatus,
                Email = user.Email
            }
        ).ToListAsync();

        if (students.Count == 0)
            return NotFound("Student not found.");

        return Ok(students);
    }

    [HttpGet("{userId}/courses")]
    public async Task<IActionResult> GetStudentCourses(string userId)
    {
        var student = await _context.StudentRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null)
            return NotFound("Student record not found.");

        var courses = await _context.Courses
            .AsNoTracking()
            .Where(c => c.ProgramCode == student.ProgramCode)
            .Select(c => new
            {
                c.CourseCode,
                c.Title,
                c.Units,
                c.Type,
                c.Year,
                c.Semester,
                RemovedFromProgram = false
            })
            .ToListAsync();

        var statuses = await _context.StudentCourseStatuses
            .AsNoTracking()
            .Where(s => s.UserId == userId && s.ProgramCode == student.ProgramCode)
            .Select(s => new
            {
                s.CourseCode,
                s.Status,
                s.CourseTitle,
                s.Units,
                s.Type,
                s.Year,
                s.Semester
            })
            .ToListAsync();

        var historicalCourses = statuses
            .Where(s => !courses.Any(c => c.CourseCode == s.CourseCode))
            .Select(s => new
            {
                s.CourseCode,
                Title = s.CourseTitle ?? s.CourseCode,
                Units = s.Units ?? 0,
                Type = s.Type ?? "LEC",
                Year = s.Year ?? 0,
                Semester = s.Semester ?? "",
                RemovedFromProgram = true
            });
        var settings = await _context.EnrollmentSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == 1);

        var enrolledCourseCodes = new List<string>();

        if (settings != null)
        {
            enrolledCourseCodes = await (
                from enrollment in _context.Enrollments.AsNoTracking()
                join offering in _context.CourseOfferings.AsNoTracking()
                    on enrollment.OfferingID equals offering.OfferingID
                where enrollment.UserId == userId
                    && offering.ProgramCode == student.ProgramCode
                    && offering.AcademicYear == settings.CurrentSchoolYear
                    && offering.Semester == settings.CurrentSemester
                select offering.CourseCode
            ).ToListAsync();
        }

        return Ok(new
        {
            Courses = courses.Concat(historicalCourses),
            Statuses = statuses,
            EnrolledCourseCodes = enrolledCourseCodes
        });
    }

    [ValidateAntiForgeryToken]
    [HttpPost("{userId}/courses/{courseCode}/enroll")]
    public async Task<IActionResult> EnrollStudent(
        string userId,
        string courseCode)
    {
        var student = await _context.StudentRecords
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null)
            return NotFound("Student record not found.");

        courseCode = courseCode.Trim().ToUpperInvariant();

        var courseExists = await _context.Courses.AnyAsync(c =>
            c.ProgramCode == student.ProgramCode &&
            c.CourseCode == courseCode);

        if (!courseExists)
            return NotFound("Course not found in the student's program.");

        var settings = await _context.EnrollmentSettings
            .FirstOrDefaultAsync(s => s.Id == 1);

        if (settings == null)
        {
            settings = new EnrollmentSettings
            {
                Id = 1,
                CurrentSemester = "1st Semester",
                CurrentSchoolYear = "2026-2027",
                EnrollmentOpen = false
            };

            _context.EnrollmentSettings.Add(settings);
            await _context.SaveChangesAsync();
        }

        var offering = await _context.CourseOfferings
            .FirstOrDefaultAsync(o =>
                o.ProgramCode == student.ProgramCode &&
                o.CourseCode == courseCode &&
                o.AcademicYear == settings.CurrentSchoolYear &&
                o.Semester == settings.CurrentSemester);

        if (offering == null)
        {
            offering = new CourseOffering
            {
                ProgramCode = student.ProgramCode,
                CourseCode = courseCode,
                AcademicYear = settings.CurrentSchoolYear,
                Semester = settings.CurrentSemester,
                AvailabilityStatus = "Available"
            };

            _context.CourseOfferings.Add(offering);
            await _context.SaveChangesAsync();
        }

       var alreadyEnrolled = await _context.Enrollments.AnyAsync(e =>
       e.UserId == userId &&
       e.OfferingID == offering.OfferingID);

        if (alreadyEnrolled)
            return Conflict("Student is already enrolled in this course.");

        var existingStatus = await _context.StudentCourseStatuses
            .FirstOrDefaultAsync(s =>
                s.UserId == userId &&
                s.ProgramCode == student.ProgramCode &&
                s.CourseCode == courseCode);

        if (existingStatus != null)
            _context.StudentCourseStatuses.Remove(existingStatus);

        _context.Enrollments.Add(new Enrollment
        {
            UserId = userId,
            OfferingID = offering.OfferingID
        });
        await _context.SaveChangesAsync();

        return Ok(new { message = "Student enrolled successfully." });
    }

    [ValidateAntiForgeryToken]
    [HttpDelete("{userId}/courses/{courseCode}/enroll")]
    public async Task<IActionResult> UnenrollStudent(
        string userId,
        string courseCode)
    {
        var student = await _context.StudentRecords
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null)
            return NotFound("Student record not found.");

        courseCode = courseCode.Trim().ToUpperInvariant();

        var settings = await _context.EnrollmentSettings
            .FirstOrDefaultAsync(s => s.Id == 1);

        if (settings == null)
            return BadRequest("Enrollment term settings have not been configured.");

        var offering = await _context.CourseOfferings
            .FirstOrDefaultAsync(o =>
                o.ProgramCode == student.ProgramCode &&
                o.CourseCode == courseCode &&
                o.AcademicYear == settings.CurrentSchoolYear &&
                o.Semester == settings.CurrentSemester);

        if (offering == null)
            return NotFound("Course offering not found.");

        var enrollment = await _context.Enrollments
            .FirstOrDefaultAsync(e =>
                e.UserId == userId &&
                e.OfferingID == offering.OfferingID);

        if (enrollment == null)
            return NotFound("Student is not enrolled in this course.");

        var existingStatus = await _context.StudentCourseStatuses
            .FirstOrDefaultAsync(s =>
                s.UserId == userId &&
                s.ProgramCode == student.ProgramCode &&
                s.CourseCode == courseCode);

        if (existingStatus != null)
            _context.StudentCourseStatuses.Remove(existingStatus);

        _context.Enrollments.Remove(enrollment);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Student unenrolled successfully." });
    }

    [ValidateAntiForgeryToken]
    [HttpPut("{userId}")]
    public async Task<IActionResult> UpdateStudent(
        string userId,
        [FromBody] UpdateStudentRecordRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var student = await _context.StudentRecords
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null)
            return NotFound("Student record not found.");

        student.FirstName = request.FirstName.Trim();
        student.MiddleName = string.IsNullOrWhiteSpace(request.MiddleName)
            ? null : request.MiddleName.Trim();
        student.LastName = request.LastName.Trim();
        student.ProgramCode = request.ProgramCode.Trim().ToUpperInvariant();
        student.YearLevel = request.YearLevel.Trim();
        student.AcademicStatus = string.IsNullOrWhiteSpace(request.AcademicStatus)
            ? null : request.AcademicStatus.Trim();

        if (student.ProgramCode != "BSCS" && student.ProgramCode != "BSIT")
            return BadRequest("Invalid program code.");

        await _context.SaveChangesAsync();

        return Ok(new { message = "Student record updated successfully." });
    }

    [ValidateAntiForgeryToken]
    [HttpPut("{userId}/courses/{courseCode}/status")]
    public async Task<IActionResult> UpdateCourseStatus(
        string userId,
        string courseCode,
        [FromBody] UpdateStudentCourseStatusRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var status = request.Status.Trim();

        if (status != "Passed" && status != "Failed")
            return BadRequest("Status must be Passed or Failed.");

        var student = await _context.StudentRecords
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null)
            return NotFound("Student record not found.");

        courseCode = courseCode.Trim().ToUpperInvariant();

        var course = await _context.Courses
            .FirstOrDefaultAsync(c =>
                c.ProgramCode == student.ProgramCode &&
                c.CourseCode == courseCode);

        var existing = await _context.StudentCourseStatuses
            .FirstOrDefaultAsync(s =>
                s.UserId == userId &&
                s.ProgramCode == student.ProgramCode &&
                s.CourseCode == courseCode);

        if (course == null && existing == null)
            return NotFound("Course not found.");

        if (existing == null)
        {
            existing = new StudentCourseStatus
            {
                UserId = userId,
                ProgramCode = student.ProgramCode,
                CourseCode = courseCode
            };

            _context.StudentCourseStatuses.Add(existing);
        }

        existing.Status = status;

        if (course != null)
        {
            existing.CourseTitle = course.Title;
            existing.Units = course.Units;
            existing.Type = course.Type;
            existing.Year = course.Year;
            existing.Semester = course.Semester;
        }

        await _context.SaveChangesAsync();

        return Ok(new { message = "Course status updated successfully." });
    }

    [ValidateAntiForgeryToken]
    [HttpDelete("{userId}/courses/{courseCode}/status")]
    public async Task<IActionResult> ClearCourseStatus(
        string userId,
        string courseCode)
    {
        var student = await _context.StudentRecords
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null)
            return NotFound("Student record not found.");

        courseCode = courseCode.Trim().ToUpperInvariant();

        var existing = await _context.StudentCourseStatuses
            .FirstOrDefaultAsync(s =>
                s.UserId == userId &&
                s.ProgramCode == student.ProgramCode &&
                s.CourseCode == courseCode);

        if (existing == null)
            return NotFound("Course status not found.");

        _context.StudentCourseStatuses.Remove(existing);

        await _context.SaveChangesAsync();

        return Ok(new { message = "Course status cleared successfully." });
    }
}