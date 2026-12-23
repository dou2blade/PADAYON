using Microsoft.EntityFrameworkCore;
using PADAYON.Models;

namespace PADAYON.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Course> Courses { get; set; }

    public DbSet<CoursePrerequisite> CoursePrerequisites { get; set; }

    public DbSet<CourseOffering> CourseOfferings { get; set; }

    public DbSet<StudentCourseStatus> StudentCourseStatuses { get; set; }

    public DbSet<Enrollment> Enrollments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Course>()
            .HasKey(c => new { c.ProgramCode, c.CourseCode });

        modelBuilder.Entity<CoursePrerequisite>()
            .HasKey(cp => new
            {
                cp.ProgramCode,
                cp.CourseCode,
                cp.PrerequisiteProgramCode,
                cp.PrerequisiteCourseCode
            });

        modelBuilder.Entity<CoursePrerequisite>()
            .HasOne<Course>()
            .WithMany()
            .HasForeignKey(cp => new
            {
                cp.ProgramCode,
                cp.CourseCode
            })
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CoursePrerequisite>()
            .HasOne<Course>()
            .WithMany()
            .HasForeignKey(cp => new
            {
                cp.PrerequisiteProgramCode,
                cp.PrerequisiteCourseCode
            })
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<CourseOffering>()
            .HasOne<Course>()
            .WithMany()
            .HasForeignKey(co => new
            {
                co.ProgramCode,
                co.CourseCode
            })
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<CourseOffering>()
            .HasIndex(co => new
            {
                co.ProgramCode,
                co.CourseCode,
                co.AcademicYear,
                co.Semester
            })
            .IsUnique();
        modelBuilder.Entity<StudentCourseStatus>()
            .HasKey(s => new
            {
                s.UserId,
                s.ProgramCode,
                s.CourseCode
            })
            .IsClustered(false);

        modelBuilder.Entity<StudentCourseStatus>()
            .HasOne<Course>()
            .WithMany()
            .HasForeignKey(s => new
            {
                s.ProgramCode,
                s.CourseCode
            })
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Enrollment>()
            .HasKey(e => e.EnrollmentID);

        modelBuilder.Entity<Enrollment>()
            .HasOne<CourseOffering>()
            .WithMany()
            .HasForeignKey(e => e.OfferingID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Enrollment>()
            .HasIndex(e => new
            {
                e.UserId,
                e.OfferingID
            })
            .IsUnique();
    }
}
