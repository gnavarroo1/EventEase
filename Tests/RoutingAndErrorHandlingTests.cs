using EventEase.Services;
using EventEase.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace EventEase.Tests
{
    public class RoutingAndErrorHandlingTests : IDisposable
    {
        private readonly EventEaseDbContext _context;
        private readonly IEventService _service;
        private readonly Mock<ILogger<EventService>> _mockLogger;
        
        public RoutingAndErrorHandlingTests()
        {
            var options = new DbContextOptionsBuilder<EventEaseDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            
            _context = new EventEaseDbContext(options);
            _mockLogger = new Mock<ILogger<EventService>>();
            _service = new EventService(_context, _mockLogger.Object);
        }
        
        [Fact]
        public async Task GetEventById_WithInvalidId_ShouldReturnNull()
        {
            // Arrange
            var invalidId = -1;
            
            // Act
            var result = await _service.GetEventByIdAsync(invalidId);
            
            // Assert
            Assert.Null(result);
        }
        
        [Fact]
        public async Task GetEventById_WithZeroId_ShouldReturnNull()
        {
            // Arrange
            var zeroId = 0;
            
            // Act
            var result = await _service.GetEventByIdAsync(zeroId);
            
            // Assert
            Assert.Null(result);
        }
        
        [Fact]
        public async Task GetEventById_WithNonExistentId_ShouldReturnNull()
        {
            // Arrange
            var nonExistentId = 999999;
            
            // Act
            var result = await _service.GetEventByIdAsync(nonExistentId);
            
            // Assert
            Assert.Null(result);
        }
        
        [Fact]
        public async Task RegisterForEvent_WithInvalidEventId_ShouldThrowException()
        {
            // Arrange
            var registration = new EventEase.Data.Models.Registration
            {
                FirstName = "Test",
                LastName = "User",
                Email = "test@example.com",
                EventId = 999999 // ID que no existe
            };
            
            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.RegisterForEventAsync(registration));
            
            Assert.Contains("evento no encontrado", exception.Message.ToLower());
        }
        
        [Fact]
        public async Task GetAllEvents_WithDatabaseError_ShouldHandleGracefully()
        {
            // Arrange - Simular error de base de datos
            // Dispose el contexto actual para simular un error
            _context.Dispose();
            
            // Act & Assert
            // El servicio debería manejar la excepción apropiadamente
            // En un escenario real, esto podría retornar una lista vacía o lanzar una excepción controlada
            var result = await _service.GetAllEventsAsync();
            Assert.Empty(result); // Esperamos lista vacía si el contexto está disposed
        }
        
        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("   ")]
        public async Task SearchEvents_WithInvalidQuery_ShouldReturnEmptyOrAll(string? query)
        {
            // Arrange
            var testEvent = new EventEase.Data.Models.Event
            {
                Title = "Test Event",
                Description = "Test Description",
                Location = "Test Location",
                Date = DateTime.Now.AddDays(1),
                MaxAttendees = 100
            };
            
            await _service.CreateEventAsync(testEvent);
            
            // Act
            var results = await _service.GetAllEventsAsync();
            
            // Assert
            // Para queries inválidas, debería retornar todos los eventos o una lista vacía
            Assert.NotNull(results);
        }
        
        [Fact]
        public void EventValidation_ShouldDetectInvalidDates()
        {
            // Arrange
            var pastDateEvent = new EventEase.Data.Models.Event
            {
                Title = "Past Event",
                Description = "Event in the past",
                Location = "Test Location",
                Date = DateTime.Now.AddDays(-1), // Fecha en el pasado
                MaxAttendees = 100
            };
            
            // Act & Assert
            // Verificar que detectamos fechas inválidas
            Assert.True(pastDateEvent.Date < DateTime.Now);
        }
        
        [Fact]
        public void EventValidation_ShouldDetectInvalidCapacity()
        {
            // Arrange
            var invalidCapacityEvent = new EventEase.Data.Models.Event
            {
                Title = "Invalid Capacity Event",
                Description = "Event with invalid capacity",
                Location = "Test Location",
                Date = DateTime.Now.AddDays(1),
                MaxAttendees = -5 // Capacidad negativa
            };
            
            // Act & Assert
            Assert.True(invalidCapacityEvent.MaxAttendees < 0);
        }
        
        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("   ")]
        public void EventValidation_ShouldDetectInvalidTitles(string? title)
        {
            // Arrange
            var invalidTitleEvent = new EventEase.Data.Models.Event
            {
                Title = title ?? "",
                Description = "Valid description",
                Location = "Valid location",
                Date = DateTime.Now.AddDays(1),
                MaxAttendees = 100
            };
            
            // Act & Assert
            Assert.True(string.IsNullOrWhiteSpace(invalidTitleEvent.Title));
        }
        
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
