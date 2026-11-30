using CampusStudy.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace CampusStudy.Data
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Subject> Subjects { get; set; } = null!;
        public DbSet<StudyRoom> StudyRooms { get; set; } = null!;
        public DbSet<TutoringSession> TutoringSessions { get; set; } = null!;
        public DbSet<SessionBooking> SessionBookings { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Subject>().HasData(
                new Subject { SubjectId = 1, CourseCode = "COMP3161", Title = "Database Management Systems", Department = "Computing" },
                new Subject { SubjectId = 2, CourseCode = "MATH1142", Title = "Calculus I", Department = "Mathematics" }
            );

            modelBuilder.Entity<StudyRoom>().HasData(
                new StudyRoom { StudyRoomId = 1, RoomCode = "SCI-201", Building = "Science Lecture Theatre", MaxCapacity = 25 },
                new StudyRoom { StudyRoomId = 2, RoomCode = "LIB-04", Building = "Main Library", MaxCapacity = 12 }
            );

            modelBuilder.Entity<TutoringSession>().HasData(
                new TutoringSession
                {
                    TutoringSessionId = 1,
                    Topic = "SQL Joins & Normalization Review",
                    StartTime = new DateTime(2026, 12, 10, 14, 0, 0),
                    DurationMins = 90,
                    SubjectId = 1,
                    StudyRoomId = 1
                },
                new TutoringSession
                {
                    TutoringSessionId = 2,
                    Topic = "Integration by Parts Workshop",
                    StartTime = new DateTime(2026, 12, 12, 10, 0, 0),
                    DurationMins = 60,
                    SubjectId = 2,
                    StudyRoomId = 2
                }
            );
        }
    }
}
