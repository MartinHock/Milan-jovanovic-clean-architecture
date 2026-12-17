using Application.Abstractions.Notifications;
using Application.Users.Register;
using Domain.Users;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Application.UnitTests.Users;

public sealed class UserRegisteredDomainEventHandlerTests
{
    [Fact]
    public async Task Handle_Should_SendWelcomeNotification()
    {
        IEmailSender sender = Substitute.For<IEmailSender>();
        var handler = new UserRegisteredDomainEventHandler(sender);
        var domainEvent = new UserRegisteredDomainEvent(Guid.NewGuid(), "user@example.com");
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        await handler.Handle(domainEvent, cancellationToken);

        sender.ReceivedCalls().Count().ShouldBe(1);
        await sender.Received(1).SendAsync(
            domainEvent.Email,
            "Welcome!",
            "Thanks for registering. We're glad to have you on board.",
            cancellationToken);
    }
}
