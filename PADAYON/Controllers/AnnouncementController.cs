using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PADAYON.Data;
using PADAYON.Models;

namespace PADAYON.Controllers;

[Authorize]
public class AnnouncementController : Controller
{
    private readonly ApplicationDbContext _context;

    public AnnouncementController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Active()
    {
        var announcements = await _context.Announcements.Where(a => !a.IsArchived).OrderByDescending(a => a.DateCreated).ToListAsync();

        return Json(announcements);
    }

    [HttpGet]
    [Authorize(Roles = "Registrar,Admin")]
    public async Task<IActionResult> Archived()
    {
        var announcements = await _context.Announcements.Where(a => a.IsArchived).OrderByDescending(a => a.DateCreated).ToListAsync();

        return Json(announcements);
    }

    [HttpPost]
    [Authorize(Roles = "Registrar,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] Announcement announcement)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        announcement.AnnouncementId = 0;
        announcement.DateCreated = DateTime.Now;
        announcement.IsArchived = false;

        _context.Announcements.Add(announcement);
        await _context.SaveChangesAsync();

        return Json(announcement);
    }

    [HttpPost]
    [Authorize(Roles = "Registrar,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [FromBody] Announcement updatedAnnouncement)
    {
        if (id != updatedAnnouncement.AnnouncementId)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var announcement = await _context.Announcements.FindAsync(id);

        if (announcement == null)
        {
            return NotFound();
        }

        announcement.Title = updatedAnnouncement.Title;
        announcement.Body = updatedAnnouncement.Body;

        await _context.SaveChangesAsync();

        return Json(announcement);
    }

    [HttpPost]
    [Authorize(Roles = "Registrar,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Archive(int id)
    {
        var announcement = await _context.Announcements.FindAsync(id);

        if (announcement == null)
        {
            return NotFound();
        }

        announcement.IsArchived = true;

        await _context.SaveChangesAsync();

        return Ok();
    }

    [HttpPost]
    [Authorize(Roles = "Registrar,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restore(int id)
    {
        var announcement = await _context.Announcements.FindAsync(id);

        if (announcement == null)
        {
            return NotFound();
        }

        announcement.IsArchived = false;

        await _context.SaveChangesAsync();

        return Ok();
    }
}