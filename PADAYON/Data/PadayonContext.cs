using Microsoft.EntityFrameworkCore;
using PADAYON.Models;

namespace PADAYON.Data;

public class PadayonContext(DbContextOptions<PadayonContext> options) : DbContext(options)
{
    public DbSet<Course> Courses => Set<Course>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>()
            .HasIndex(course => new { course.ProgramCode, course.Code })
            .IsUnique();

        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, ProgramCode = "BSCS", Year = 1, Semester = "1st Semester", Type = "LEC", Code = "COMP 001", Name = "Introduction to Computing", Units = 3, Prerequisite = "None" },
            new Course { Id = 2, ProgramCode = "BSCS", Year = 1, Semester = "1st Semester", Type = "LEC", Code = "COMP 002", Name = "Computer Programming 1", Units = 3, Prerequisite = "None" },
            new Course { Id = 3, ProgramCode = "BSCS", Year = 1, Semester = "2nd Semester", Type = "LEC", Code = "COMP 003", Name = "Computer Programming 2", Units = 3, Prerequisite = "COMP 002" },
            new Course { Id = 4, ProgramCode = "BSCS", Year = 2, Semester = "1st Semester", Type = "LEC", Code = "COSC 201", Name = "Data Structures and Algorithms", Units = 3, Prerequisite = "COMP 001" },
            new Course { Id = 5, ProgramCode = "BSCS", Year = 3, Semester = "Summer Term", Type = "LAB", Code = "COSC 306", Name = "Practicum / OJT (240 hrs)", Units = 3, Prerequisite = "COSC 201" },
            new Course { Id = 6, ProgramCode = "BSIT", Year = 1, Semester = "1st Semester", Type = "LEC", Code = "INTE 101", Name = "Introduction to Computing", Units = 3, Prerequisite = "None" },
            new Course { Id = 7, ProgramCode = "BSIT", Year = 1, Semester = "2nd Semester", Type = "LEC", Code = "INTE 102", Name = "Computer Programming", Units = 3, Prerequisite = "INTE 101" },
            new Course { Id = 8, ProgramCode = "BSIT", Year = 3, Semester = "Summer Term", Type = "LAB", Code = "ITEC 399", Name = "Industry Immersion / OJT", Units = 3, Prerequisite = "INTE 102" });
    }
}
