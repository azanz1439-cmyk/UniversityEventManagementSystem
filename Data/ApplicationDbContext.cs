using Microsoft.EntityFrameworkCore;
using UniversityEventManagement.Models;

namespace UniversityEventManagement.Data
{
    /// <summary>
    /// EF Core database context. Maps the domain models to SQL Server tables
    /// and configures keys, relationships and constraints via the fluent API.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<Registration> Registrations => Set<Registration>();
        public DbSet<Attendance> Attendances => Set<Attendance>();
        public DbSet<Feedback> Feedbacks => Set<Feedback>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---- User ----
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.UserId);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Role).HasMaxLength(20);
            });

            // ---- Event ----
            modelBuilder.Entity<Event>(entity =>
            {
                entity.HasKey(e => e.EventId);
                entity.HasOne(e => e.Creator)
                      .WithMany(u => u.CreatedEvents)
                      .HasForeignKey(e => e.CreatedBy)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ---- Registration ----
            modelBuilder.Entity<Registration>(entity =>
            {
                entity.HasKey(r => r.RegistrationId);
                entity.HasOne(r => r.Student)
                      .WithMany(u => u.Registrations)
                      .HasForeignKey(r => r.StudentId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(r => r.Event)
                      .WithMany(e => e.Registrations)
                      .HasForeignKey(r => r.EventId)
                      .OnDelete(DeleteBehavior.Cascade);
                // Prevent duplicate registration of same student for same event.
                entity.HasIndex(r => new { r.StudentId, r.EventId }).IsUnique();
            });

            // ---- Attendance ----
            modelBuilder.Entity<Attendance>(entity =>
            {
                entity.HasKey(a => a.AttendanceId);
                entity.HasOne(a => a.Student)
                      .WithMany(u => u.AttendanceRecords)
                      .HasForeignKey(a => a.StudentId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(a => a.Event)
                      .WithMany(e => e.AttendanceRecords)
                      .HasForeignKey(a => a.EventId)
                      // Avoid multiple cascade paths in SQL Server.
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(a => new { a.StudentId, a.EventId }).IsUnique();
            });

            // ---- Feedback ----
            modelBuilder.Entity<Feedback>(entity =>
            {
                entity.HasKey(f => f.FeedbackId);
                entity.HasOne(f => f.Student)
                      .WithMany(u => u.Feedbacks)
                      .HasForeignKey(f => f.StudentId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(f => f.Event)
                      .WithMany(e => e.Feedbacks)
                      .HasForeignKey(f => f.EventId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(f => new { f.StudentId, f.EventId }).IsUnique();
            });
        }
    }
}
