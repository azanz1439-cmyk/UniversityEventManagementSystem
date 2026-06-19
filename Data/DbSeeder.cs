using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UniversityEventManagement.Models;

namespace UniversityEventManagement.Data
{
    /// <summary>
    /// Applies pending migrations and seeds default users and sample events so
    /// the application is usable immediately after first run.
    /// </summary>
    public static class DbSeeder
    {
        public static void Seed(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Ensure the database schema exists (applies migrations).
            context.Database.Migrate();

            var hasher = new PasswordHasher<User>();

            if (!context.Users.Any())
            {
                var admin = new User
                {
                    Name = "System Administrator",
                    Email = "admin@university.edu",
                    Role = "Admin"
                };
                admin.Password = hasher.HashPassword(admin, "Admin@123");

                var student1 = new User
                {
                    Name = "Ali Khan",
                    Email = "ali@university.edu",
                    Role = "Student"
                };
                student1.Password = hasher.HashPassword(student1, "Student@123");

                var student2 = new User
                {
                    Name = "Sara Ahmed",
                    Email = "sara@university.edu",
                    Role = "Student"
                };
                student2.Password = hasher.HashPassword(student2, "Student@123");

                context.Users.AddRange(admin, student1, student2);
                context.SaveChanges();

                if (!context.Events.Any())
                {
                    context.Events.AddRange(
                        new Event
                        {
                            Title = "Tech Innovation Summit 2026",
                            Description = "A summit showcasing student tech projects and industry talks.",
                            Category = "Technical",
                            Venue = "Main Auditorium",
                            EventDate = DateTime.Today.AddDays(14),
                            StartTime = new TimeSpan(9, 0, 0),
                            EndTime = new TimeSpan(13, 0, 0),
                            Capacity = 200,
                            Status = "Upcoming",
                            CreatedBy = admin.UserId
                        },
                        new Event
                        {
                            Title = "Inter-University Sports Gala",
                            Description = "Annual sports competition across departments.",
                            Category = "Sports",
                            Venue = "University Ground",
                            EventDate = DateTime.Today.AddDays(30),
                            StartTime = new TimeSpan(8, 0, 0),
                            EndTime = new TimeSpan(17, 0, 0),
                            Capacity = 500,
                            Status = "Upcoming",
                            CreatedBy = admin.UserId
                        },
                        new Event
                        {
                            Title = "Cultural Night",
                            Description = "An evening of music, drama and cultural performances.",
                            Category = "Cultural",
                            Venue = "Open Air Theatre",
                            EventDate = DateTime.Today.AddDays(7),
                            StartTime = new TimeSpan(18, 0, 0),
                            EndTime = new TimeSpan(22, 0, 0),
                            Capacity = 300,
                            Status = "Upcoming",
                            CreatedBy = admin.UserId
                        }
                    );
                    context.SaveChanges();
                }
            }
        }
    }
}
