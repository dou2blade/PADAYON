using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PADAYON.Models;
using PADAYON.Services;

namespace PADAYON.Controllers.Api;

[ApiController]
[Authorize(Roles = "Admin,Registrar")]
[Route("api/announcements")]
public class AnnouncementsController(IAnnouncementService announcementService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List active or archived announcements")]
    public async Task<ActionResult<IReadOnlyList<AnnouncementResponse>>> Get(
        [FromQuery] bool archived, CancellationToken cancellationToken) =>
        Ok(await announcementService.GetAsync(archived, cancellationToken));

    [HttpPost]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Publish an announcement")]
    public async Task<ActionResult<AnnouncementResponse>> Create(
        AnnouncementRequest request, CancellationToken cancellationToken)
    {
        var announcement = await announcementService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { archived = false }, announcement);
    }

    [HttpPut("{id:int}")]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Update an announcement")]
    public async Task<ActionResult<AnnouncementResponse>> Update(
        int id, AnnouncementRequest request, CancellationToken cancellationToken)
    {
        var announcement = await announcementService.UpdateAsync(id, request, cancellationToken);
        return announcement is null ? NotFound() : Ok(announcement);
    }

    [HttpPatch("{id:int}/archive")]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Archive or restore an announcement")]
    public async Task<ActionResult<AnnouncementResponse>> SetArchived(
        int id, AnnouncementArchiveRequest request, CancellationToken cancellationToken)
    {
        var announcement = await announcementService.SetArchivedAsync(id, request.Archived, cancellationToken);
        return announcement is null ? NotFound() : Ok(announcement);
    }
}
