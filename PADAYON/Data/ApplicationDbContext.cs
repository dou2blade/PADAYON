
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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Course composite primary key
        modelBuilder.Entity<Course>()
            .HasKey(c => new { c.ProgramCode, c.CourseCode });

        // CoursePrerequisite composite primary key
        modelBuilder.Entity<CoursePrerequisite>()
            .HasKey(cp => new
            {
                cp.ProgramCode,
                cp.CourseCode,
                cp.PrerequisiteProgramCode,
                cp.PrerequisiteCourseCode
            });

        // Relationship to the dependent course
        modelBuilder.Entity<CoursePrerequisite>()
            .HasOne<Course>()
            .WithMany()
            .HasForeignKey(cp => new
            {
                cp.ProgramCode,
                cp.CourseCode
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Relationship to the prerequisite course
        modelBuilder.Entity<CoursePrerequisite>()
            .HasOne<Course>()
            .WithMany()
            .HasForeignKey(cp => new
            {
                cp.PrerequisiteProgramCode,
                cp.PrerequisiteCourseCode
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
