using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PADAYON.Models;

namespace PADAYON.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole, string>(options)
{
    public DbSet<Announcement> Announcements { get; set; }

    public DbSet<SupportTicket> SupportTickets { get; set; }

    public DbSet<TicketReply> TicketReplies { get; set; }

    public DbSet<Course> Courses { get; set; }

    public DbSet<CourseOffering> CourseOfferings { get; set; }

    public DbSet<Enrollment> Enrollments { get; set; }

    public DbSet<CoursePrerequisite> CoursePrerequisites { get; set; }

    public DbSet<StudentRecord> StudentRecords { get; set; }

    public DbSet<StudentCourseStatus> StudentCourseStatuses { get; set; }

    public DbSet<EnrollmentSettings> EnrollmentSettings { get; set; }

    public DbSet<StudentEnrollmentConfirmation> StudentEnrollmentConfirmations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Course>()
            .HasKey(c => new { c.ProgramCode, c.CourseCode });

        modelBuilder.Entity<CoursePrerequisite>()
            .HasKey(p => new
            {
                p.ProgramCode,
                p.CourseCode,
                p.PrerequisiteProgramCode,
                p.PrerequisiteCourseCode
            });

        modelBuilder.Entity<CourseOffering>()
            .HasOne<Course>()
            .WithMany()
            .HasForeignKey(o => new
            {
                o.ProgramCode,
                o.CourseCode
            })
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CourseOffering>()
            .HasIndex(o => new
            {
                o.ProgramCode,
                o.CourseCode,
                o.AcademicYear,
                o.Semester
            });

        modelBuilder.Entity<CourseOffering>()
            .ToTable("CourseOfferings", table => table.ExcludeFromMigrations());

        modelBuilder.Entity<Enrollment>()
            .ToTable("Enrollments", table => table.ExcludeFromMigrations());

        modelBuilder.Entity<Enrollment>()
            .HasOne<CourseOffering>()
            .WithMany()
            .HasForeignKey(e => e.OfferingID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Enrollment>()
            .HasIndex(e => e.OfferingID);

        modelBuilder.Entity<Enrollment>()
            .HasIndex(e => new
            {
                e.UserId,
                e.OfferingID
            });

        modelBuilder.Entity<CoursePrerequisite>()
            .HasOne<Course>()
            .WithMany()
            .HasForeignKey(p => new
            {
                p.ProgramCode,
                p.CourseCode
            })
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CoursePrerequisite>()
            .HasOne<Course>()
            .WithMany()
            .HasForeignKey(p => new
            {
                p.PrerequisiteProgramCode,
                p.PrerequisiteCourseCode
            })
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<StudentRecord>()
            .HasKey(s => s.UserId);

        modelBuilder.Entity<StudentRecord>()
            .HasIndex(s => s.StudentNumber)
            .IsUnique();

        modelBuilder.Entity<StudentRecord>()
            .HasOne<ApplicationUser>()
            .WithOne()
            .HasForeignKey<StudentRecord>(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StudentCourseStatus>()
            .HasKey(s => new
            {
                s.UserId,
                s.ProgramCode,
                s.CourseCode
            });

        modelBuilder.Entity<StudentCourseStatus>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StudentEnrollmentConfirmation>()
            .HasIndex(c => new
            {
                c.UserId,
                c.AcademicYear,
                c.Semester
            })
            .IsUnique();

        modelBuilder.Entity<StudentEnrollmentConfirmation>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        }
}