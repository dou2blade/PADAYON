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

        return Ok(new
        {
            Courses = courses.Concat(historicalCourses),
            Statuses = statuses
        });
    }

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
}