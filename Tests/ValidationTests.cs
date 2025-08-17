using Xunit;
using System.Net.Mail;

namespace EventEase.Tests;

public class ValidationTests
{
    [Theory]
    [InlineData("test@example.com", true)]
    [InlineData("user.name@domain.com", true)]
    [InlineData("valid+email@test.org", true)]
    [InlineData("invalid-email", false)]
    [InlineData("@invalid.com", false)]
    [InlineData("invalid@", false)]
    [InlineData("", false)]
    public void IsValidEmail_ShouldReturnExpectedResult(string email, bool expected)
    {
        // Act
        var result = IsValidEmail(email);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData("ValidName", true)]
    [InlineData("Juan Carlos", true)]
    public void IsValidName_ShouldReturnExpectedResult(string name, bool expected)
    {
        // Act
        var result = !string.IsNullOrWhiteSpace(name);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void RegistrationForm_ShouldBeValid_WhenAllRequiredFieldsProvided()
    {
        // Arrange
        var firstName = "Juan";
        var lastName = "Pérez";
        var email = "juan@test.com";

        // Act
        var isValid = !string.IsNullOrWhiteSpace(firstName) &&
                     !string.IsNullOrWhiteSpace(lastName) &&
                     !string.IsNullOrWhiteSpace(email) &&
                     IsValidEmail(email);

        // Assert
        Assert.True(isValid);
    }

    [Fact]
    public void RegistrationForm_ShouldBeInvalid_WhenMissingRequiredFields()
    {
        // Arrange
        var firstName = "";
        var lastName = "Pérez";
        var email = "juan@test.com";

        // Act
        var isValid = !string.IsNullOrWhiteSpace(firstName) &&
                     !string.IsNullOrWhiteSpace(lastName) &&
                     !string.IsNullOrWhiteSpace(email) &&
                     IsValidEmail(email);

        // Assert
        Assert.False(isValid);
    }

    [Fact]
    public void RegistrationForm_ShouldBeInvalid_WhenInvalidEmail()
    {
        // Arrange
        var firstName = "Juan";
        var lastName = "Pérez";
        var email = "invalid-email";

        // Act
        var isValid = !string.IsNullOrWhiteSpace(firstName) &&
                     !string.IsNullOrWhiteSpace(lastName) &&
                     !string.IsNullOrWhiteSpace(email) &&
                     IsValidEmail(email);

        // Assert
        Assert.False(isValid);
    }

    // Helper method (copiado de EventRegister.razor)
    private bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            var addr = new MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}
