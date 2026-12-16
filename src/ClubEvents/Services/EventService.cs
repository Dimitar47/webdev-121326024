using ClubEvents.Data;
using ClubEvents.Models;
using Microsoft.EntityFrameworkCore;

namespace ClubEvents.Services;

public class EventService : IEventService
{
    private readonly ApplicationDbContext _context;

    public EventService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Event>> GetPublishedEventsAsync()
    {
        return await _context.Events
            .Include(e => e.Registrations)
            .Where(e => e.IsPublished)
            .OrderBy(e => e.Date)
            .ToListAsync();
    }
}
