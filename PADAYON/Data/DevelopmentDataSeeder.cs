using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PADAYON.Models;

namespace PADAYON.Data;

public static class DevelopmentDataSeeder
{
    private static readonly string[] Roles = ["Student", "Admin", "Registrar"];

    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var context = scopedServices.GetRequiredService<PadayonContext>();
        var roleManager = scopedServices.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scopedServices.GetRequiredService<UserManager<AppUser>>();
        var logger = scopedServices.GetRequiredService<ILoggerFactory>().CreateLogger("DevelopmentDataSeeder");

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                EnsureSucceeded(result, $"creating the {role} role");
            }
        }

        var accounts = new[]
        {
            new SeedAccount(
                "student@iskolarngbayan.pup.edu.ph", "Student", "StudentPassword",
                new AppUser
                {
                    FirstName = "Juan", MiddleName = "Reyes", LastName = "Dela Cruz",
                    Campus = "Manila (PUP)", College = "CCIS", ProgramCode = "BSCS",
                    StudentNumber = "2024-00481-MN-0", YearLevel = "2nd", Block = "2",
                    StartDate = new DateOnly(2024, 8, 21),
                    AcademicStatus = "Has Failed Subject (COMP 002)", HonorsStanding = "Not Eligible"
                }),
            new SeedAccount(
                "ccis.admin@pup.edu.ph", "Admin", "AdminPassword",
                new AppUser
                {
                    FirstName = "Marco", MiddleName = "Santos", LastName = "Lim",
                    Campus = "Manila (PUP)", College = "CCIS",
                    EmployeeId = "CCIS-ADM-01",
                    Department = "College of Computer and Information Science (Admin)"
                }),
            new SeedAccount(
                "registrar@pup.edu.ph", "Registrar", "RegistrarPassword",
                new AppUser
                {
                    FirstName = "Elena", MiddleName = "Mendoza", LastName = "Ramos",
                    Campus = "Manila (PUP)", College = "ALL",
                    EmployeeId = "REG-2020-001",
                    Department = "Office of the University Registrar"
                })
        };

        var seededStudent = await userManager.FindByEmailAsync(accounts[0].Email);
        foreach (var account in accounts)
        {
            var user = await userManager.FindByEmailAsync(account.Email);
            if (user is null)
            {
                var password = configuration[$"SeedUsers:{account.PasswordKey}"];
                if (string.IsNullOrWhiteSpace(password))
                {
                    logger.LogWarning(
                        "Development seed user {Email} was not created. Configure SeedUsers:{PasswordKey} with User Secrets.",
                        account.Email, account.PasswordKey);
                    continue;
                }

                user = account.User;
                user.UserName = account.Email;
                user.Email = account.Email;
                user.EmailConfirmed = true;
                var createResult = await userManager.CreateAsync(user, password);
                EnsureSucceeded(createResult, $"creating the development user {account.Email}");
            }

            if (!await userManager.IsInRoleAsync(user, account.Role))
            {
                var roleResult = await userManager.AddToRoleAsync(user, account.Role);
                EnsureSucceeded(roleResult, $"assigning the {account.Role} role to {account.Email}");
            }

            if (account.Role == "Student")
            {
                seededStudent = user;
            }
        }

        if (await context.Announcements.CountAsync() == 0)
        {
            context.Announcements.AddRange(
                new Announcement
                {
                    Title = "Enrollment Schedule Notice",
                    Body = "Wait for the Registrar to open the enrollment period.",
                    PublishedAt = new DateTimeOffset(2026, 12, 10, 0, 0, 0, TimeSpan.Zero)
                },
                new Announcement
                {
                    Title = "SY 2025-2026 Orientation",
                    Body = "CCIS orientation completed.",
                    PublishedAt = new DateTimeOffset(2026, 8, 15, 0, 0, 0, TimeSpan.Zero),
                    Archived = true
                });
        }

        if (seededStudent is not null &&
            !await context.StudentCourseRecords.AnyAsync(record => record.StudentId == seededStudent.Id))
        {
            var starterRecords = await context.Courses
                .Where(course => course.ProgramCode == "BSCS" && (course.Code == "COMP 001" || course.Code == "COMP 002"))
                .ToListAsync();

            foreach (var course in starterRecords)
            {
                context.StudentCourseRecords.Add(new StudentCourseRecord
                {
                    StudentId = seededStudent.Id,
                    CourseCode = course.Code,
                    Passed = course.Code == "COMP 001",
                    Failed = course.Code == "COMP 002",
                    ProgramCode = course.ProgramCode,
                    CourseName = course.Name,
                    Year = course.Year,
                    Semester = course.Semester,
                    Type = course.Type,
                    Units = course.Units,
                    Prerequisite = course.Prerequisite
                });
            }
        }

        await context.SaveChangesAsync();
    }

    private static void EnsureSucceeded(IdentityResult result, string operation)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Identity failed while {operation}: {errors}");
        }
    }

    private sealed record SeedAccount(string Email, string Role, string PasswordKey, AppUser User);
}
