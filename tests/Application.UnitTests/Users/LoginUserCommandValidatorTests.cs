using FluentValidation.Results;
using Application.Users.Login;

namespace Application.UnitTests.Users;

public sealed class LoginUserCommandValidatorTests
{
    private readonly LoginUserCommandValidator _validator = new();

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    public void Validate_Should_RejectInvalidEmail(string email)
    {
        ValidationResult result = _validator.Validate(new LoginUserCommand(email, "Password123"));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(LoginUserCommand.Email));
    }

    [Fact]
    public void Validate_Should_RejectEmptyPassword()
    {
        ValidationResult result = _validator.Validate(new LoginUserCommand("user@example.com", ""));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(LoginUserCommand.Password));
    }

    [Fact]
    public void Validate_Should_AcceptWellFormedCredentials()
    {
        ValidationResult result = _validator.Validate(new LoginUserCommand("user@example.com", "Password123"));

        result.IsValid.ShouldBeTrue();
    }
}
