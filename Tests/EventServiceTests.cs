using Xunit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using EventEase.Services;
using EventEase.Data;
using EventEase.Data.Models;

namespace EventEase.Tests;

public class EventServiceTests : IDisposable
{
    private readonly EventEaseDbContext _context;
    private readonly EventService _service;

    public EventServiceTests()
    {
        // Crear base de datos en memoria para cada test
        var options = new DbContextOptionsBuilder<EventEaseDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new EventEaseDbContext(options);
        
        // Crear un logger simple para testing
        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        var logger = loggerFactory.CreateLogger<EventService>();
        
        _service = new EventService(_context, logger);

        // Agregar datos de prueba
        SeedTestData();
    }

    private void SeedTestData()
    {
        var events = new List<Event>
        {
            new Event
            {
                Id = 1,
                Title = "Test Event 1",
                Description = "Test Description 1",
                Date = DateTime.Now.AddDays(5),
                Location = "Test Location 1",
                MaxAttendees = 100,
                CurrentAttendees = 0,
                Category = "Technology",
                ImageUrl = "test1.jpg",
                IsActive = true
            },
            new Event
            {
                Id = 2,
                Title = "Test Event 2",
                Description = "Test Description 2",
                Date = DateTime.Now.AddDays(-5), // Evento pasado
                Location = "Test Location 2",
                MaxAttendees = 50,
                CurrentAttendees = 50, // Evento lleno
                Category = "Education",
                ImageUrl = "test2.jpg",
                IsActive = true
            }
        };

        _context.Events.AddRange(events);
        _context.SaveChanges();
    }

    [Fact]
    public async Task GetAllEventsAsync_ShouldReturnAllActiveEvents()
    {
        // Act
        var result = await _service.GetAllEventsAsync();

        // Assert
        Assert.NotEmpty(result);
        Assert.Equal(2, result.Count());
        Assert.All(result, e => Assert.True(e.IsActive));
    }

    [Fact]
    public async Task GetEventByIdAsync_ShouldReturnEvent_WhenEventExists()
    {
        // Act
        var result = await _service.GetEventByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Event 1", result.Title);
        Assert.Equal("Technology", result.Category);
    }

    [Fact]
    public async Task GetEventByIdAsync_ShouldReturnNull_WhenEventNotExists()
    {
        // Act
        var result = await _service.GetEventByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task RegisterForEventAsync_ShouldCreateRegistration_WhenValid()
    {
        // Arrange
        var registration = new Registration
        {
            EventId = 1,
            FirstName = "Juan",
            LastName = "Pérez",
            Email = "juan@test.com",
            Phone = "123456789",
            Company = "Test Company",
            Position = "Developer",
            SpecialRequirements = ""
        };

        // Act
        await _service.RegisterForEventAsync(registration);

        // Assert
        var registrations = await _context.Registrations.ToListAsync();
        Assert.Single(registrations);
        Assert.Equal("juan@test.com", registrations[0].Email);

        // Verificar que se actualizó el contador
        var eventUpdated = await _context.Events.FindAsync(1);
        Assert.Equal(1, eventUpdated!.CurrentAttendees);
    }

    [Fact]
    public async Task RegisterForEventAsync_ShouldThrowException_WhenEventIsFull()
    {
        // Arrange
        var registration = new Registration
        {
            EventId = 2, // Evento lleno (50/50)
            FirstName = "Ana",
            LastName = "García",
            Email = "ana@test.com",
            Phone = "987654321",
            Company = "Test Company 2",
            Position = "Manager",
            SpecialRequirements = ""
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.RegisterForEventAsync(registration));
        
        Assert.Contains("completo", exception.Message); // Mensaje en español
    }

    [Fact]
    public async Task RegisterForEventAsync_ShouldThrowException_WhenDuplicateEmail()
    {
        // Arrange
        var registration1 = new Registration
        {
            EventId = 1,
            FirstName = "Carlos",
            LastName = "López",
            Email = "carlos@test.com",
            Phone = "555666777",
            Company = "Test Company",
            Position = "Analyst",
            SpecialRequirements = ""
        };

        var registration2 = new Registration
        {
            EventId = 1,
            FirstName = "Carlos",
            LastName = "López",
            Email = "carlos@test.com", // Mismo email
            Phone = "555666777",
            Company = "Test Company",
            Position = "Analyst",
            SpecialRequirements = ""
        };

        // Act
        await _service.RegisterForEventAsync(registration1);

        // Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.RegisterForEventAsync(registration2));
        
        Assert.Contains("Ya existe", exception.Message); // Mensaje en español
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
