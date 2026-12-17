using Application.Users.Login;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Users;

public sealed class LoginUserCommandValidatorTests
{
    private readonly LoginUserCommandValidator _validator = new();

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    public void Validate_Should_RejectInvalidEmail(string email)
    {
        var command = new LoginUserCommand(email, "Password123");

        _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Validate_Should_RejectEmptyPassword()
    {
        var command = new LoginUserCommand("user@example.com", "");

        _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Validate_Should_AcceptWellFormedCredentials()
    {
        var command = new LoginUserCommand("user@example.com", "Password123");

        _validator.TestValidate(command).ShouldNotHaveAnyValidationErrors();
    }
}
