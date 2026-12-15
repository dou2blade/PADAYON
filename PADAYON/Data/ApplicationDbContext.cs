using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PADAYON.Models;

namespace PADAYON.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole, string>(options)
{
        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);   // required for the Identity tables

            builder.Entity<UserProfile>(e =>
            {
                e.HasIndex(p => p.UserId).IsUnique();
                e.HasIndex(p => p.StudentNumber).IsUnique();
                e.HasIndex(p => p.EmployeeNumber).IsUnique();

                e.HasOne(p => p.User)
                .WithOne()
                .HasForeignKey<UserProfile>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            });
        }
}