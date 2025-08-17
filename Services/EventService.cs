using EventEase.Data;
using EventEase.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Services
{
    public class EventService : IEventService
    {
        private readonly EventEaseDbContext _context;
        private readonly ILogger<EventService> _logger;

        public EventService(EventEaseDbContext context, ILogger<EventService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Event>> GetAllEventsAsync()
        {
            try
            {
                return await _context.Events
                    .Where(e => e.IsActive)
                    .Include(e => e.Registrations)
                    .OrderBy(e => e.Date)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo todos los eventos");
                return new List<Event>();
            }
        }

        public async Task<Event?> GetEventByIdAsync(int id)
        {
            try
            {
                return await _context.Events
                    .Include(e => e.Registrations)
                    .FirstOrDefaultAsync(e => e.Id == id && e.IsActive);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo evento con ID {EventId}", id);
                return null;
            }
        }

        public async Task<Event> CreateEventAsync(Event eventItem)
        {
            try
            {
                eventItem.CreatedAt = DateTime.UtcNow;
                _context.Events.Add(eventItem);
                await _context.SaveChangesAsync();
                return eventItem;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creando nuevo evento");
                throw;
            }
        }

        public async Task<Event?> UpdateEventAsync(Event eventItem)
        {
            try
            {
                var existingEvent = await _context.Events.FindAsync(eventItem.Id);
                if (existingEvent == null)
                    return null;

                existingEvent.Title = eventItem.Title;
                existingEvent.Description = eventItem.Description;
                existingEvent.Date = eventItem.Date;
                existingEvent.Location = eventItem.Location;
                existingEvent.MaxAttendees = eventItem.MaxAttendees;
                existingEvent.ImageUrl = eventItem.ImageUrl;
                existingEvent.Category = eventItem.Category;
                existingEvent.IsActive = eventItem.IsActive;

                await _context.SaveChangesAsync();
                return existingEvent;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error actualizando evento con ID {EventId}", eventItem.Id);
                throw;
            }
        }

        public async Task<bool> DeleteEventAsync(int id)
        {
            try
            {
                var eventItem = await _context.Events.FindAsync(id);
                if (eventItem == null)
                    return false;

                // Soft delete
                eventItem.IsActive = false;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error eliminando evento con ID {EventId}", id);
                return false;
            }
        }

        public async Task<List<Registration>> GetEventRegistrationsAsync(int eventId)
        {
            try
            {
                return await _context.Registrations
                    .Where(r => r.EventId == eventId)
                    .Include(r => r.Event)
                    .OrderBy(r => r.RegistrationDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo registraciones para evento {EventId}", eventId);
                return new List<Registration>();
            }
        }

        public async Task<Registration> RegisterForEventAsync(Registration registration)
        {
            try
            {
                // Verificar si ya existe una registración para este email en este evento
                var existingRegistration = await _context.Registrations
                    .FirstOrDefaultAsync(r => r.EventId == registration.EventId && 
                                            r.Email == registration.Email);

                if (existingRegistration != null)
                {
                    throw new InvalidOperationException("Ya existe una registración para este email en este evento");
                }

                // Verificar si el evento tiene capacidad
                var eventItem = await _context.Events
                    .Include(e => e.Registrations)
                    .FirstOrDefaultAsync(e => e.Id == registration.EventId);

                if (eventItem == null)
                {
                    throw new InvalidOperationException("Evento no encontrado");
                }

                if (eventItem.CurrentAttendees >= eventItem.MaxAttendees)
                {
                    throw new InvalidOperationException("El evento está completo");
                }

                registration.RegistrationDate = DateTime.UtcNow;
                _context.Registrations.Add(registration);
                
                // Actualizar contador de asistentes
                eventItem.CurrentAttendees++;

                await _context.SaveChangesAsync();
                return registration;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registrando para evento {EventId}", registration.EventId);
                throw;
            }
        }

        public async Task<bool> CancelRegistrationAsync(int registrationId)
        {
            try
            {
                var registration = await _context.Registrations
                    .Include(r => r.Event)
                    .FirstOrDefaultAsync(r => r.Id == registrationId);

                if (registration == null)
                    return false;

                _context.Registrations.Remove(registration);
                
                // Actualizar contador de asistentes
                registration.Event.CurrentAttendees--;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelando registración {RegistrationId}", registrationId);
                return false;
            }
        }
    }
}
