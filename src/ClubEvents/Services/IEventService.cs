using ClubEvents.Models;

namespace ClubEvents.Services;

public interface IEventService
{
    Task<IEnumerable<Event>> GetPublishedEventsAsync();
}
