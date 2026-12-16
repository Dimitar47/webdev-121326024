using ClubEvents.Data;
using ClubEvents.Models;
using ClubEvents.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ClubEvents.Tests;

public class EventServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _context;
    private readonly EventService _service;

    public EventServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ApplicationDbContext(options);
        _context.Database.EnsureCreated();

        _service = new EventService(_context);
    }

    public void Dispose()
    {
        _connection.Dispose();
        _context.Dispose();
    }

    [Fact]
    public async Task GetPublishedEventsAsync_ReturnsOnlyPublishedEvents_AC_1()
    {
        // Arrange
        var user = new ApplicationUser { Id = "user1", UserName = "organizer@test.com", Email = "organizer@test.com" };
        var club = new Club { Id = 1, Name = "Tech Club", OwnerId = "user1", Owner = user };
        _context.Users.Add(user);
        _context.Clubs.Add(club);

        var pubEvent = new Event
        {
            Id = 1,
            Title = "Published Event",
            Description = "Test desc",
            Date = DateTime.UtcNow.AddDays(1),
            Location = "Online",
            MaxCapacity = 50,
            ClubId = 1,
            IsPublished = true
        };

        var unpubEvent = new Event
        {
            Id = 2,
            Title = "Unpublished Event",
            Description = "Test desc 2",
            Date = DateTime.UtcNow.AddDays(2),
            Location = "Offline",
            MaxCapacity = 30,
            ClubId = 1,
            IsPublished = false
        };

        _context.Events.AddRange(pubEvent, unpubEvent);
        await _context.SaveChangesAsync();

        // Act
        var result = (await _service.GetPublishedEventsAsync()).ToList();

        // Assert
        Assert.Single(result);
        Assert.Equal("Published Event", result[0].Title);
        Assert.True(result[0].IsPublished);
    }

    [Fact]
    public async Task GetPublishedEventsAsync_EmptyWhenNoPublishedEvents_AC_1()
    {
        // Arrange
        var user = new ApplicationUser { Id = "user1", UserName = "organizer@test.com", Email = "organizer@test.com" };
        var club = new Club { Id = 1, Name = "Tech Club", OwnerId = "user1", Owner = user };
        _context.Users.Add(user);
        _context.Clubs.Add(club);

        var unpubEvent = new Event
        {
            Id = 1,
            Title = "Unpublished Event",
            Description = "Test desc",
            Date = DateTime.UtcNow.AddDays(1),
            Location = "Online",
            MaxCapacity = 50,
            ClubId = 1,
            IsPublished = false
        };

        _context.Events.Add(unpubEvent);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetPublishedEventsAsync();

        // Assert
        Assert.Empty(result);
    }
}
