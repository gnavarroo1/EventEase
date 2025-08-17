using Xunit;
using EventEase.Services;

namespace EventEase.Tests;

public class UserSessionServiceTests
{
    [Fact]
    public void GetSession_ShouldReturnNewSession_WhenCreated()
    {
        // Arrange
        var service = new UserSessionService();

        // Act
        var session = service.GetSession();

        // Assert
        Assert.NotNull(session);
        Assert.Empty(session.ViewedEvents);
        Assert.Empty(session.RegisteredEvents);
        Assert.Null(session.UserName);
        Assert.Null(session.Email);
    }

    [Fact]
    public void SetUserInfo_ShouldUpdateSessionInfo()
    {
        // Arrange
        var service = new UserSessionService();
        var name = "Juan Pérez";
        var email = "juan@test.com";

        // Act
        service.SetUserInfo(name, email);
        var session = service.GetSession();

        // Assert
        Assert.Equal(name, session.UserName);
        Assert.Equal(email, session.Email);
    }

    [Fact]
    public void AddViewedEvent_ShouldAddEventId_WhenNotExists()
    {
        // Arrange
        var service = new UserSessionService();
        var eventId = 1;

        // Act
        service.AddViewedEvent(eventId);
        var session = service.GetSession();

        // Assert
        Assert.Contains(eventId, session.ViewedEvents);
        Assert.Single(session.ViewedEvents);
    }

    [Fact]
    public void AddViewedEvent_ShouldNotDuplicate_WhenEventAlreadyViewed()
    {
        // Arrange
        var service = new UserSessionService();
        var eventId = 1;

        // Act
        service.AddViewedEvent(eventId);
        service.AddViewedEvent(eventId); // Agregar el mismo evento otra vez

        var session = service.GetSession();

        // Assert
        Assert.Single(session.ViewedEvents);
        Assert.Contains(eventId, session.ViewedEvents);
    }

    [Fact]
    public void AddRegisteredEvent_ShouldAddEventId_WhenNotExists()
    {
        // Arrange
        var service = new UserSessionService();
        var eventId = 2;

        // Act
        service.AddRegisteredEvent(eventId);
        var session = service.GetSession();

        // Assert
        Assert.Contains(eventId, session.RegisteredEvents);
        Assert.Single(session.RegisteredEvents);
    }

    [Fact]
    public void ClearSession_ShouldResetAllData()
    {
        // Arrange
        var service = new UserSessionService();
        service.SetUserInfo("Test User", "test@test.com");
        service.AddViewedEvent(1);
        service.AddRegisteredEvent(2);

        // Act
        service.ClearSession();
        var session = service.GetSession();

        // Assert
        Assert.Null(session.UserName);
        Assert.Null(session.Email);
        Assert.Empty(session.ViewedEvents);
        Assert.Empty(session.RegisteredEvents);
    }
}
