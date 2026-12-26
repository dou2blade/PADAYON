using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PADAYON.Data;
using PADAYON.Models;
using PADAYON.ViewModels;
using System.Security.Claims;

namespace PADAYON.Controllers;

[ApiController]
[Route("api/course-map")]
[Authorize]
public class CourseMapController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CourseMapController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("{programCode}")]
    public async Task<IActionResult> GetCourses(string programCode)
    {
        programCode = programCode.Trim().ToUpperInvariant();

        if (programCode != "BSCS" && programCode != "BSIT")
            return BadRequest("Invalid program code.");

        var courses = await _context.Courses
            .AsNoTracking()
            .Where(c => c.ProgramCode == programCode)
            .OrderBy(c => c.Year)
            .ThenBy(c => c.Semester)
            .ThenBy(c => c.CourseCode)
            .ToListAsync();

        var prerequisites = await _context.CoursePrerequisites
            .AsNoTracking()
            .Where(p => p.ProgramCode == programCode)
            .ToListAsync();

        var result = courses.Select(course => new
        {
            id = course.CourseCode,
            code = course.CourseCode,
            name = course.Title,
            units = course.Units,
            type = course.Type,
            year = course.Year,
            semester = course.Semester,
            prereq = string.Join(", ",
                prerequisites
                    .Where(p => p.CourseCode == course.CourseCode)
                    .Select(p => p.PrerequisiteCourseCode))
        });

        return Ok(result);
    }

        [HttpGet("student-statuses")]
    public async Task<IActionResult> GetStudentStatuses()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var student = await _context.StudentRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null)
            return NotFound("Student record not found.");

        var programCode = student.ProgramCode;

        var courses = await _context.Courses
            .AsNoTracking()
            .Where(c => c.ProgramCode == programCode)
            .Select(c => c.CourseCode)
            .ToListAsync();

        var records = await _context.StudentCourseStatuses
            .AsNoTracking()
            .Where(s => s.UserId == userId &&
                        s.ProgramCode == programCode)
            .ToListAsync();

        var passed = records
            .Where(s => s.Status == "Passed")
            .Select(s => s.CourseCode.ToUpperInvariant())
            .ToHashSet();

        var failed = records
            .Where(s => s.Status == "Failed")
            .Select(s => s.CourseCode.ToUpperInvariant())
            .ToHashSet();

        var settings = await _context.EnrollmentSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == 1);

        var enrolled = new HashSet<string>();

        if (settings != null)
        {
            var enrolledCodes = await (
                from enrollment in _context.Enrollments.AsNoTracking()
                join offering in _context.CourseOfferings.AsNoTracking()
                    on enrollment.OfferingID equals offering.OfferingID
                where enrollment.UserId == userId
                    && offering.ProgramCode == programCode
                    && offering.AcademicYear == settings.CurrentSchoolYear
                    && offering.Semester == settings.CurrentSemester
                select offering.CourseCode
            ).ToListAsync();

            enrolled = enrolledCodes
                .Select(c => c.ToUpperInvariant())
                .ToHashSet();
        }

        var prerequisites = await _context.CoursePrerequisites
            .AsNoTracking()
            .Where(p => p.ProgramCode == programCode)
            .ToListAsync();

        var results = courses.Select(course =>
        {
            var code = course.ToUpperInvariant();

            if (passed.Contains(code))
                return new { courseCode = course, status = "PASSED", reason = "Subject Passed" };

            if (enrolled.Contains(code))
                return new { courseCode = course, status = "TAKING", reason = "Currently Enrolled" };

            var prereqs = prerequisites
                .Where(p => p.CourseCode == course)
                .Select(p => p.PrerequisiteCourseCode)
                .ToList();

            var failedPrereqs = prereqs
                .Where(p => failed.Contains(p.ToUpperInvariant()))
                .ToList();

            if (failedPrereqs.Count > 0)
                return new { courseCode = course, status = "BLOCKED", reason = $"Prerequisite failed: {string.Join(", ", failedPrereqs)}" };

            var missing = prereqs
                .Where(p => !passed.Contains(p.ToUpperInvariant()))
                .ToList();

            if (missing.Count > 0)
                return new { courseCode = course, status = "BLOCKED", reason = $"Prerequisite not yet passed: {string.Join(", ", missing)}" };

            if (failed.Contains(code))
                return new { courseCode = course, status = "ELIGIBLE", reason = "Failed previously - Eligible to retake" };

            return new
            {
                courseCode = course,
                status = "ELIGIBLE",
                reason = prereqs.Count > 0
                    ? $"Prerequisites passed: {string.Join(", ", prereqs)}"
                    : "No prerequisites"
            };
        });

        return Ok(new
        {
            programCode,
            statuses = results
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Registrar")]
    public async Task<IActionResult> SaveCourse([FromBody] CourseMapRequest request)
    {
        var programCode = request.ProgramCode.Trim().ToUpperInvariant();
        var courseCode = request.CourseCode.Trim().ToUpperInvariant();
        var originalCode = request.OriginalCourseCode?.Trim().ToUpperInvariant();

        if (programCode != "BSCS" && programCode != "BSIT")
            return BadRequest("Invalid program code.");

        if (string.IsNullOrWhiteSpace(courseCode))
            return BadRequest("Course code is required.");

        if (string.IsNullOrWhiteSpace(request.Title))
            return BadRequest("Course name is required.");

        if (request.Units < 0 || request.Units > 5)
            return BadRequest("Units must be between 0 and 5.");

        if (request.Year < 1 || request.Year > 4)
            return BadRequest("Invalid year.");

        if (request.Type != "LEC" && request.Type != "LAB")
            return BadRequest("Invalid course type.");

        var validSemesters = request.Year == 3
            ? new[] { "1st Semester", "2nd Semester", "Summer Term" }
            : new[] { "1st Semester", "2nd Semester" };

        if (!validSemesters.Contains(request.Semester))
            return BadRequest("Invalid semester for the selected year.");

        var prerequisites = request.Prerequisites
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Select(p => p.Trim().ToUpperInvariant())
            .Distinct()
            .ToList();

        if (prerequisites.Contains(courseCode))
            return BadRequest("A course cannot be its own prerequisite.");

        if (originalCode != null && prerequisites.Contains(originalCode))
            return BadRequest("A course cannot use its previous code as its own prerequisite.");

        var existing = originalCode == null
            ? null
            : await _context.Courses.FirstOrDefaultAsync(c =>
                c.ProgramCode == programCode &&
                c.CourseCode == originalCode);

        if (originalCode != null && existing == null)
            return NotFound("Course to edit was not found.");

        var duplicate = await _context.Courses.AnyAsync(c =>
            c.ProgramCode == programCode &&
            c.CourseCode == courseCode &&
            c.CourseCode != originalCode);

        if (duplicate)
            return BadRequest("A course with this code already exists.");

        var prerequisiteCourses = await _context.Courses
            .Where(c => c.ProgramCode == programCode &&
                        prerequisites.Contains(c.CourseCode))
            .Select(c => c.CourseCode)
            .ToListAsync();

        if (prerequisiteCourses.Count != prerequisites.Count)
            return BadRequest("One or more prerequisite courses do not exist in this program.");

        if (await WouldCreateCycle(programCode, courseCode, originalCode, prerequisites))
        {
            return BadRequest("This prerequisite selection would create a circular dependency.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            if (existing != null)
            {
                var isRenaming = originalCode != courseCode;

                if (isRenaming)
                {
                    await _context.Database.ExecuteSqlRawAsync(
                        "ALTER TABLE CourseOfferings NOCHECK CONSTRAINT FK_CourseOfferings_Courses_ProgramCode_CourseCode;");

                    await _context.Database.ExecuteSqlRawAsync(
                        "ALTER TABLE CoursePrerequisites NOCHECK CONSTRAINT FK_CoursePrerequisites_Courses_ProgramCode_CourseCode;");

                    await _context.Database.ExecuteSqlRawAsync(
                        "ALTER TABLE CoursePrerequisites NOCHECK CONSTRAINT FK_CoursePrerequisites_Courses_PrerequisiteProgramCode_PrerequisiteCourseCode;");
                }

                await _context.Database.ExecuteSqlInterpolatedAsync(
                    $"DELETE FROM CoursePrerequisites WHERE ProgramCode = {programCode} AND CourseCode = {originalCode}");

                if (isRenaming)
                {
                    await _context.Database.ExecuteSqlInterpolatedAsync(
                        $"UPDATE CoursePrerequisites SET PrerequisiteCourseCode = {courseCode} WHERE PrerequisiteProgramCode = {programCode} AND PrerequisiteCourseCode = {originalCode}");

                    await _context.Database.ExecuteSqlInterpolatedAsync(
                        $"UPDATE CourseOfferings SET CourseCode = {courseCode} WHERE ProgramCode = {programCode} AND CourseCode = {originalCode}");

                    await _context.Database.ExecuteSqlInterpolatedAsync(
                        $"UPDATE StudentCourseStatuses SET CourseCode = {courseCode} WHERE ProgramCode = {programCode} AND CourseCode = {originalCode}");

                    await _context.Database.ExecuteSqlInterpolatedAsync(
                        $"UPDATE Courses SET CourseCode = {courseCode}, Title = {request.Title.Trim()}, Units = {request.Units}, Type = {request.Type}, Year = {request.Year}, Semester = {request.Semester} WHERE ProgramCode = {programCode} AND CourseCode = {originalCode}");

                    _context.Entry(existing).State = EntityState.Detached;

                    await _context.Database.ExecuteSqlRawAsync(
                        "ALTER TABLE CourseOfferings WITH CHECK CHECK CONSTRAINT FK_CourseOfferings_Courses_ProgramCode_CourseCode;");

                    await _context.Database.ExecuteSqlRawAsync(
                        "ALTER TABLE CoursePrerequisites WITH CHECK CHECK CONSTRAINT FK_CoursePrerequisites_Courses_ProgramCode_CourseCode;");

                    await _context.Database.ExecuteSqlRawAsync(
                        "ALTER TABLE CoursePrerequisites WITH CHECK CHECK CONSTRAINT FK_CoursePrerequisites_Courses_PrerequisiteProgramCode_PrerequisiteCourseCode;");
                }
                else
                {
                    existing.Title = request.Title.Trim();
                    existing.Units = request.Units;
                    existing.Type = request.Type;
                    existing.Year = request.Year;
                    existing.Semester = request.Semester;
                }
            }
            else
            {
                _context.Courses.Add(new Course
                {
                    ProgramCode = programCode,
                    CourseCode = courseCode,
                    Title = request.Title.Trim(),
                    Units = request.Units,
                    Type = request.Type,
                    Year = request.Year,
                    Semester = request.Semester
                });
            }

            await _context.SaveChangesAsync();

            foreach (var prerequisite in prerequisites)
            {
                _context.CoursePrerequisites.Add(new CoursePrerequisite
                {
                    ProgramCode = programCode,
                    CourseCode = courseCode,
                    PrerequisiteProgramCode = programCode,
                    PrerequisiteCourseCode = prerequisite
                });
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new { message = "Course saved successfully." });
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, "Unable to save the course. Check its existing references.");
        }
    }

    [HttpDelete("{programCode}/{courseCode}")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Registrar")]
    public async Task<IActionResult> DeleteCourse(
        string programCode,
        string courseCode)
    {
        programCode = programCode.Trim().ToUpperInvariant();
        courseCode = courseCode.Trim().ToUpperInvariant();

        if (programCode != "BSCS" && programCode != "BSIT")
            return BadRequest("Invalid program code.");

        var course = await _context.Courses.FirstOrDefaultAsync(c =>
            c.ProgramCode == programCode &&
            c.CourseCode == courseCode);

        if (course == null)
            return NotFound("Course was not found.");

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var ownPrerequisites = await _context.CoursePrerequisites
                .Where(p =>
                    p.ProgramCode == programCode &&
                    p.CourseCode == courseCode)
                .ToListAsync();

            _context.CoursePrerequisites.RemoveRange(ownPrerequisites);
            await _context.SaveChangesAsync();

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return Ok(new { message = "Course deleted successfully." });
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();

            return Conflict(
                "This course cannot be deleted because it is referenced by another course, an offering, or a student record.");
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();

            return StatusCode(500, "Unable to delete the course.");
        }
    }

    private async Task<bool> WouldCreateCycle(string programCode, string courseCode, string? originalCode, List<string> prerequisites)
    {
        var existingLinks = await _context.CoursePrerequisites
            .AsNoTracking()
            .ToListAsync();

        string Key(string program, string code) =>
            $"{program}|{code}";

        var target = Key(programCode, courseCode);
        var oldTarget = originalCode == null
            ? target
            : Key(programCode, originalCode);

        var graph = new Dictionary<string, List<string>>();

        foreach (var link in existingLinks)
        {
            var dependent = Key(link.ProgramCode, link.CourseCode);
            var prerequisite = Key(link.PrerequisiteProgramCode, link.PrerequisiteCourseCode);

            if (dependent == oldTarget)
                continue;

            if (prerequisite == oldTarget)
                prerequisite = target;

            if (!graph.ContainsKey(dependent))
                graph[dependent] = new List<string>();

            graph[dependent].Add(prerequisite);
        }

        foreach (var prerequisite in prerequisites)
        {
            var prerequisiteKey = Key(programCode, prerequisite);
            var visited = new HashSet<string>();

            bool CanReachTarget(string current)
            {
                if (current == target)
                    return true;

                if (!visited.Add(current))
                    return false;

                if (!graph.TryGetValue(current, out var next))
                    return false;

                return next.Any(CanReachTarget);
            }

            if (CanReachTarget(prerequisiteKey))
                return true;
        }

        return false;
    }
}