using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PADAYON.Models;
using PADAYON.Services;

namespace PADAYON.Controllers.Api;

[ApiController]
[Authorize]
[Route("api/portal")]
public class PortalController(
    IPortalService portalService,
    UserManager<AppUser> userManager) : ControllerBase
{
    [HttpGet("me")]
    [EndpointSummary("Get the signed-in user's profile")]
    public async Task<ActionResult<ProfileResponse>> GetMe(CancellationToken cancellationToken)
    {
        var profile = await portalService.GetProfileAsync(userManager.GetUserId(User)!, cancellationToken);
        return profile is null ? NotFound() : Ok(profile);
    }

    [HttpGet("dashboard")]
    [Authorize(Roles = "Student")]
    [EndpointSummary("Get the student dashboard data")]
    public async Task<ActionResult<StudentDashboardResponse>> GetDashboard(CancellationToken cancellationToken)
    {
        var dashboard = await portalService.GetDashboardAsync(userManager.GetUserId(User)!, cancellationToken);
        return dashboard is null ? NotFound() : Ok(dashboard);
    }

    [HttpGet("enrollment")]
    [Authorize(Roles = "Student")]
    [EndpointSummary("Get the student's enrollment options")]
    public async Task<ActionResult<EnrollmentPageResponse>> GetEnrollment(CancellationToken cancellationToken)
    {
        var enrollment = await portalService.GetEnrollmentAsync(userManager.GetUserId(User)!, cancellationToken);
        return enrollment is null ? NotFound() : Ok(enrollment);
    }

    [HttpPut("enrollment")]
    [Authorize(Roles = "Student")]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Enroll in or drop an eligible course")]
    public async Task<IActionResult> SetEnrollment(
        EnrollmentToggleRequest request, CancellationToken cancellationToken)
    {
        var updated = await portalService.SetEnrollmentAsync(
            userManager.GetUserId(User)!, request, cancellationToken);
        return updated
            ? NoContent()
            : Problem(statusCode: StatusCodes.Status409Conflict,
                title: "Enrollment change rejected",
                detail: "Enrollment may be closed, confirmed, or the course may not be eligible.");
    }

    [HttpPost("enrollment/confirm")]
    [Authorize(Roles = "Student")]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Confirm and lock the student's enrollment")]
    public async Task<IActionResult> ConfirmEnrollment(CancellationToken cancellationToken)
    {
        var confirmed = await portalService.ConfirmEnrollmentAsync(
            userManager.GetUserId(User)!, cancellationToken);
        return confirmed
            ? NoContent()
            : Problem(statusCode: StatusCodes.Status409Conflict,
                title: "Enrollment confirmation rejected",
                detail: "Enrollment must be open and not already confirmed.");
    }

    [HttpGet("subjects")]
    [Authorize(Roles = "Student")]
    [EndpointSummary("Get the student's course history")]
    public async Task<ActionResult<SubjectsPageResponse>> GetSubjects(CancellationToken cancellationToken)
    {
        var subjects = await portalService.GetSubjectsAsync(userManager.GetUserId(User)!, cancellationToken);
        return subjects is null ? NotFound() : Ok(subjects);
    }

    [HttpGet("term")]
    [EndpointSummary("Get current academic term and enrollment state")]
    public async Task<ActionResult<TermResponse>> GetTerm(CancellationToken cancellationToken) =>
        Ok(await portalService.GetTermAsync(cancellationToken));

    [HttpPut("term")]
    [Authorize(Roles = "Admin,Registrar")]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Update the active academic term")]
    public async Task<ActionResult<TermResponse>> UpdateTerm(
        TermUpdateRequest request, CancellationToken cancellationToken) =>
        Ok(await portalService.UpdateTermAsync(request, cancellationToken));

    [HttpPut("term/enrollment")]
    [Authorize(Roles = "Admin,Registrar")]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Open or close student enrollment")]
    public async Task<ActionResult<TermResponse>> SetEnrollmentOpen(
        EnrollmentOpenRequest request, CancellationToken cancellationToken) =>
        Ok(await portalService.SetEnrollmentOpenAsync(request.IsOpen, cancellationToken));

    [HttpGet("students")]
    [Authorize(Roles = "Admin,Registrar")]
    [EndpointSummary("Search student records")]
    public async Task<ActionResult<IReadOnlyList<ProfileResponse>>> SearchStudents(
        [FromQuery] string query, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return BadRequest(new ProblemDetails { Title = "Search text is required." });
        }

        return Ok(await portalService.SearchStudentsAsync(query, cancellationToken));
    }

    [HttpGet("students/{studentId}")]
    [Authorize(Roles = "Admin,Registrar")]
    [EndpointSummary("Get a student's course record")]
    public async Task<ActionResult<StudentRecordResponse>> GetStudentRecord(
        string studentId, CancellationToken cancellationToken)
    {
        var record = await portalService.GetStudentRecordAsync(studentId, cancellationToken);
        return record is null ? NotFound() : Ok(record);
    }

    [HttpPut("students/{studentId}")]
    [Authorize(Roles = "Admin,Registrar")]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Update a student's profile details")]
    public async Task<IActionResult> UpdateStudent(
        string studentId, StudentProfileUpdateRequest request, CancellationToken cancellationToken)
    {
        var updated = await portalService.UpdateStudentAsync(studentId, request, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpPut("students/{studentId}/courses/{courseCode}/tag")]
    [Authorize(Roles = "Admin,Registrar")]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Record a student's passed or failed course status")]
    public async Task<IActionResult> SetCourseTag(
        string studentId, string courseCode, CourseTagRequest request, CancellationToken cancellationToken)
    {
        var updated = await portalService.SetStudentCourseTagAsync(
            studentId, courseCode, request, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpPut("students/{studentId}/courses/{courseCode}/enrollment")]
    [Authorize(Roles = "Admin,Registrar")]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Manually enroll or unenroll a student")]
    public async Task<IActionResult> SetStudentEnrollment(
        string studentId, string courseCode, CourseEnrollmentRequest request, CancellationToken cancellationToken)
    {
        var updated = await portalService.SetStaffEnrollmentAsync(
            studentId, courseCode, request.Enroll, cancellationToken);
        return updated
            ? NoContent()
            : Problem(statusCode: StatusCodes.Status409Conflict,
                title: "Manual enrollment rejected",
                detail: "Manual overrides are available only while enrollment is closed and the course exists.");
    }

    [HttpPut("staff-profile")]
    [Authorize(Roles = "Admin,Registrar")]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Update the signed-in staff member's profile")]
    public async Task<IActionResult> UpdateStaffProfile(
        StaffProfileUpdateRequest request, CancellationToken cancellationToken)
    {
        var updated = await portalService.UpdateStaffProfileAsync(
            userManager.GetUserId(User)!, request, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpPost("password")]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Change the signed-in user's password")]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Unauthorized();
        }

        var result = await userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!result.Succeeded)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Password was not changed.",
                Detail = string.Join(" ", result.Errors.Select(error => error.Description))
            });
        }

        return NoContent();
    }
}
