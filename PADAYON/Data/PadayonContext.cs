using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using PADAYON.Models;

namespace PADAYON.Data;

public class PadayonContext(DbContextOptions<PadayonContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<AcademicTerm> AcademicTerms => Set<AcademicTerm>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<StudentCourseRecord> StudentCourseRecords => Set<StudentCourseRecord>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<SupportTicketReply> SupportTicketReplies => Set<SupportTicketReply>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Course>()
            .HasIndex(course => new { course.ProgramCode, course.Code })
            .IsUnique();

        modelBuilder.Entity<AppUser>()
            .HasIndex(user => user.StudentNumber)
            .IsUnique()
            .HasFilter("[StudentNumber] IS NOT NULL");

        modelBuilder.Entity<StudentCourseRecord>()
            .HasIndex(record => new { record.StudentId, record.CourseCode })
            .IsUnique();

        modelBuilder.Entity<SupportTicket>()
            .HasMany(ticket => ticket.Replies)
            .WithOne(reply => reply.Ticket)
            .HasForeignKey(reply => reply.SupportTicketId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AcademicTerm>().HasData(
            new AcademicTerm { Id = 1, Semester = "1st Semester", SchoolYear = "2025-2026", EnrollmentOpen = false });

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
