using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PADAYON.Data;
using PADAYON.Models;

namespace PADAYON.Controllers
{
    public class CourseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CourseController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Courses.ToListAsync());
        }

        public async Task<IActionResult> Details(string programCode, string courseCode)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c =>
                    c.ProgramCode == programCode &&
                    c.CourseCode == courseCode);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ProgramCode,CourseCode,Title,Units,Classification,Term")]
            Course course)
        {
            if (ModelState.IsValid)
            {
                _context.Add(course);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(course);
        }

        public async Task<IActionResult> Edit(string programCode, string courseCode)
        {
            var course = await _context.Courses
                .FindAsync(programCode, courseCode);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            string programCode,
            string courseCode,
            [Bind("ProgramCode,CourseCode,Title,Units,Classification,Term")]
            Course course)
        {
            if (programCode != course.ProgramCode ||
                courseCode != course.CourseCode)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingCourse = await _context.Courses
                    .FindAsync(programCode, courseCode);

                if (existingCourse == null)
                {
                    return NotFound();
                }

                existingCourse.Title = course.Title;
                existingCourse.Units = course.Units;
                existingCourse.Classification = course.Classification;
                existingCourse.Term = course.Term;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(course);
        }

        // GET: Course/Delete
        public async Task<IActionResult> Delete(string programCode, string courseCode)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c =>
                    c.ProgramCode == programCode &&
                    c.CourseCode == courseCode);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(
            string programCode,
            string courseCode)
        {
            var course = await _context.Courses
                .FindAsync(programCode, courseCode);

            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}