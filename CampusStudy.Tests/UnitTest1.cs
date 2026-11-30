using System.Net;
using System.Net.Http.Json;
using CampusStudy.Controllers;
using CampusStudy.Data;
using CampusStudy.Models;
using CampusStudy.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CampusStudy.Tests
{
    public class SessionTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public SessionTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    services.RemoveAll<DbContextOptions<AppDbContext>>();
                    services.AddDbContext<AppDbContext>(options =>
                        options.UseInMemoryDatabase("CampusStudyIntegrationDb"));
                });
            });
        }

        private AppDbContext CreateInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var db = new AppDbContext(options);
            db.Subjects.Add(new Subject
            {
                SubjectId = 1,
                CourseCode = "COMP3161",
                Title = "Database Management Systems",
                Department = "Computing"
            });
            db.StudyRooms.Add(new StudyRoom
            {
                StudyRoomId = 1,
                RoomCode = "SCI-201",
                Building = "Science Lecture Theatre",
                MaxCapacity = 25
            });
            db.TutoringSessions.AddRange(
                new TutoringSession
                {
                    TutoringSessionId = 1,
                    Topic = "SQL Joins Review",
                    StartTime = DateTime.Now.AddDays(2),
                    DurationMins = 60,
                    SubjectId = 1,
                    StudyRoomId = 1
                },
                new TutoringSession
                {
                    TutoringSessionId = 2,
                    Topic = "Normalization Workshop",
                    StartTime = DateTime.Now.AddDays(3),
                    DurationMins = 90,
                    SubjectId = 1,
                    StudyRoomId = 1
                }
            );
            db.SaveChanges();
            return db;
        }

        [Fact]
        public async Task GetAverageSessionDurationAsync_ReturnsCorrectAverage()
        {
            using var db = CreateInMemoryDb();
            var service = new SessionAnalyticsService(db);

            var average = await service.GetAverageSessionDurationAsync();

            Assert.Equal(75.0, average);
        }

        [Fact]
        public void Details_ValidId_ReturnsViewWithSession()
        {
            using var db = CreateInMemoryDb();
            var analytics = new SessionAnalyticsService(db);
            var controller = new SessionsController(db, analytics, NullLogger<SessionsController>.Instance);

            var result = controller.Details(1);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<TutoringSession>(viewResult.Model);
            Assert.Equal("SQL Joins Review", model.Topic);
        }

        [Fact]
        public void Details_InvalidId_ReturnsNotFound()
        {
            using var db = CreateInMemoryDb();
            var analytics = new SessionAnalyticsService(db);
            var controller = new SessionsController(db, analytics, NullLogger<SessionsController>.Instance);

            var result = controller.Details(999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task ApiPostSessionWithoutToken_ReturnsUnauthorized()
        {
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            var response = await client.PostAsJsonAsync("/api/sessions", new
            {
                topic = "Unauthorized Session",
                startTime = DateTime.Now.AddDays(5),
                durationMins = 60,
                subjectId = 1,
                studyRoomId = 1
            });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
