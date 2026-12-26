using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PADAYON.Models;
using PADAYON.Services;

namespace PADAYON.Controllers.Api;

[ApiController]
[Authorize]
[Route("api/programs/{programCode}/courses")]
public class CoursesController(ICourseService courseService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List courses in a program")]
    [ProducesResponseType(typeof(IReadOnlyList<CourseResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CourseResponse>>> GetByProgram(
        string programCode, CancellationToken cancellationToken) =>
        Ok(await courseService.GetByProgramAsync(programCode, cancellationToken));

    [HttpGet("{id:int}")]
    [EndpointSummary("Get a course by ID")]
    [ProducesResponseType(typeof(CourseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseResponse>> Get(
        string programCode, int id, CancellationToken cancellationToken)
    {
        var course = await courseService.GetAsync(programCode, id, cancellationToken);
        return course is null ? NotFound() : Ok(course);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Registrar")]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Add a course to a program")]
    [ProducesResponseType(typeof(CourseResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CourseResponse>> Create(
        string programCode, CourseRequest request, CancellationToken cancellationToken)
    {
        var course = await courseService.CreateAsync(programCode, request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { programCode, id = course.Id }, course);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Registrar")]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Update a course")]
    [ProducesResponseType(typeof(CourseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseResponse>> Update(
        string programCode, int id, CourseRequest request, CancellationToken cancellationToken)
    {
        var course = await courseService.UpdateAsync(programCode, id, request, cancellationToken);
        return course is null ? NotFound() : Ok(course);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Registrar")]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Delete a course")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        string programCode, int id, CancellationToken cancellationToken)
    {
        var deleted = await courseService.DeleteAsync(programCode, id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
