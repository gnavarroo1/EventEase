using EventEase.Data.Models;

namespace EventEase.Services
{
    public interface IEventService
    {
        Task<List<Event>> GetAllEventsAsync();
        Task<Event?> GetEventByIdAsync(int id);
        Task<Event> CreateEventAsync(Event eventItem);
        Task<Event?> UpdateEventAsync(Event eventItem);
        Task<bool> DeleteEventAsync(int id);
        Task<List<Registration>> GetEventRegistrationsAsync(int eventId);
        Task<Registration> RegisterForEventAsync(Registration registration);
        Task<bool> CancelRegistrationAsync(int registrationId);
    }
}
