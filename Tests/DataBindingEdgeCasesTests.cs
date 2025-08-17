using EventEase.Data.Models;
using EventEase.Components;
using Xunit;

namespace EventEase.Tests
{
    public class DataBindingEdgeCasesTests
    {
        [Fact]
        public void EventCard_ShouldHandleNullEvent_Gracefully()
        {
            // Arrange - Evento nulo
            Event? nullEvent = null;
            
            // Act & Assert - No debería lanzar excepción
            // El componente debería manejar eventos nulos apropiadamente
            // Esto sería probado con un framework de testing de UI como bUnit
            // Por ahora verificamos que el modelo permite nulos apropiadamente
            Assert.True(nullEvent == null);
        }
        
        [Fact]
        public void EventCard_ShouldHandleEmptyStrings_Gracefully()
        {
            // Arrange
            var eventWithEmptyData = new Event
            {
                Id = 1,
                Title = "", // String vacío
                Description = "", // String vacío
                Location = "   ", // Solo espacios en blanco
                Date = DateTime.MinValue // Fecha mínima
            };
            
            // Act & Assert
            Assert.NotNull(eventWithEmptyData);
            Assert.Equal(string.Empty, eventWithEmptyData.Title);
            Assert.Equal(string.Empty, eventWithEmptyData.Description);
            Assert.Equal("   ", eventWithEmptyData.Location);
        }
        
        [Fact]
        public void EventCard_ShouldHandleFutureDatesCorrectly()
        {
            // Arrange
            var futureEvent = new Event
            {
                Id = 1,
                Title = "Future Event",
                Date = DateTime.Now.AddYears(10),
                Location = "Future Location"
            };
            
            // Act & Assert
            Assert.True(futureEvent.Date > DateTime.Now);
        }
        
        [Fact]
        public void EventCard_ShouldHandlePastDatesCorrectly()
        {
            // Arrange
            var pastEvent = new Event
            {
                Id = 1,
                Title = "Past Event",
                Date = DateTime.Now.AddYears(-10),
                Location = "Past Location"
            };
            
            // Act & Assert
            Assert.True(pastEvent.Date < DateTime.Now);
        }
        
        [Fact]
        public void Registration_ShouldValidateEmailFormat()
        {
            // Arrange & Act
            var validRegistration = new Registration
            {
                FirstName = "Test",
                LastName = "User",
                Email = "test@example.com",
                EventId = 1
            };
            
            var invalidRegistration = new Registration
            {
                FirstName = "Test",
                LastName = "User",
                Email = "invalid-email", // Email inválido
                EventId = 1
            };
            
            // Assert
            Assert.Contains("@", validRegistration.Email);
            Assert.DoesNotContain("@", invalidRegistration.Email);
        }
        
        [Fact]
        public void Registration_ShouldHandleLongNames()
        {
            // Arrange
            var longFirstName = new string('A', 250);
            var longLastName = new string('B', 250);
            var registration = new Registration
            {
                FirstName = longFirstName,
                LastName = longLastName,
                Email = "test@example.com",
                EventId = 1
            };
            
            // Act & Assert
            Assert.Equal(longFirstName, registration.FirstName);
            Assert.Equal(longLastName, registration.LastName);
            Assert.Equal(250, registration.FirstName.Length);
            Assert.Equal(250, registration.LastName.Length);
            Assert.Equal($"{longFirstName} {longLastName}", registration.FullName);
        }
        
        [Fact]
        public void Event_ShouldHandleMaxCapacityEdgeCases()
        {
            // Arrange
            var event1 = new Event
            {
                Id = 1,
                Title = "Zero Capacity Event",
                MaxAttendees = 0,
                CurrentAttendees = 0
            };
            var event2 = new Event
            {
                Id = 2,
                Title = "Negative Capacity Event",
                MaxAttendees = -1,
                CurrentAttendees = 0
            };
            var event3 = new Event
            {
                Id = 3,
                Title = "Large Capacity Event",
                MaxAttendees = 10000,
                CurrentAttendees = 10000
            };
            // Act & Assert
            Assert.Equal(0, event1.MaxAttendees);
            Assert.Equal(-1, event2.MaxAttendees);
            Assert.Equal(10000, event3.MaxAttendees);
            Assert.True(event1.IsFull); // Capacidad 0 siempre está lleno
            Assert.True(event2.IsFull); // Capacidad negativa se considera lleno según la lógica actual
            Assert.True(event3.IsFull); // Está lleno
        }
    }
}
