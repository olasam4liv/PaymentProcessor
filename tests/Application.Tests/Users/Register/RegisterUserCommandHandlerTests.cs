using Application.Abstractions.Authentication;
using Application.Users.GetById;
using Application.Users.Register;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using SharedKernel;

namespace Application.Tests.Users.Register;

/// <summary>
/// Unit tests for RegisterUserCommandHandler.
/// Tests user registration logic including validation, duplicate checks, and domain events.
/// </summary>
public class RegisterUserCommandHandlerTests
{
    private readonly Mock<IIdentityService> _identityServiceMock;
    private readonly RegisterUserCommandHandler _handler;

    public RegisterUserCommandHandlerTests()
    {
        _identityServiceMock = new Mock<IIdentityService>();
        _handler = new RegisterUserCommandHandler(_identityServiceMock.Object);
    }

    [Fact]
    public async Task Handle_WhenEmailDoesNotExist_ShouldCreateUser()
    {
        // Arrange
        RegisterUserCommand command = new(
            Email: "test@example.com",
            FirstName: "John",
            LastName: "Doe",
            Password: "Password123!");

        _identityServiceMock
            .Setup(x => x.EmailExistsAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _identityServiceMock
            .Setup(x => x.CreateUserAsync(It.IsAny<User>(), command.Password, It.IsAny<CancellationToken>()))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        Result<UserResponse> result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Data.ShouldNotBeNull();
        result.Data.Email.ShouldBe(command.Email);
        result.Data.FirstName.ShouldBe(command.FirstName);
        result.Data.LastName.ShouldBe(command.LastName);

        _identityServiceMock.Verify(
            x => x.CreateUserAsync(
                It.Is<User>(u => u.Email == command.Email && u.FirstName == command.FirstName),
                command.Password,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenEmailAlreadyExists_ShouldReturnFailure()
    {
        // Arrange
        RegisterUserCommand command = new(
            Email: "existing@example.com",
            FirstName: "John",
            LastName: "Doe",
            Password: "Password123!");

        _identityServiceMock
            .Setup(x => x.EmailExistsAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        Result<UserResponse> result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.Message.ShouldNotBeNullOrEmpty();

        _identityServiceMock.Verify(
            x => x.CreateUserAsync(It.IsAny<User>(), It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenUserCreationFails_ShouldReturnFailureWithErrors()
    {
        // Arrange
        RegisterUserCommand command = new(
            Email: "test@example.com",
            FirstName: "John",
            LastName: "Doe",
            Password: "weak");

        IdentityError[] identityErrors = new[]
        {
            new IdentityError { Code = "PasswordTooShort", Description = "Password is too short" },
            new IdentityError { Code = "PasswordRequiresNonAlphanumeric", Description = "Password requires special character" }
        };

        _identityServiceMock
            .Setup(x => x.EmailExistsAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _identityServiceMock
            .Setup(x => x.CreateUserAsync(It.IsAny<User>(), command.Password, It.IsAny<CancellationToken>()))
            .ReturnsAsync(IdentityResult.Failed(identityErrors));

        // Act
        Result<UserResponse> result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.Message.ShouldContain("Password is too short");
        result.Message.ShouldContain("Password requires special character");
    }

    [Fact]
    public async Task Handle_WhenUserCreated_ShouldRaiseDomainEvent()
    {
        // Arrange
        RegisterUserCommand command = new(
            Email: "test@example.com",
            FirstName: "John",
            LastName: "Doe",
            Password: "Password123!");

        User? capturedUser = null;

        _identityServiceMock
            .Setup(x => x.EmailExistsAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _identityServiceMock
            .Setup(x => x.CreateUserAsync(It.IsAny<User>(), command.Password, It.IsAny<CancellationToken>()))
            .ReturnsAsync(IdentityResult.Success)
            .Callback<User, string, CancellationToken>((user, _, _) => capturedUser = user);

        _identityServiceMock
            .Setup(x => x.GenerateEmailConfirmationTokenAsync(It.IsAny<User>()))
            .ReturnsAsync("confirmation-token");

        // Act
        Result<UserResponse> result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        capturedUser.ShouldNotBeNull();
        capturedUser.DomainEvents.ShouldNotBeEmpty();
        capturedUser.DomainEvents.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Handle_WhenUserCreated_ShouldSetUserPropertiesCorrectly()
    {
        // Arrange
        RegisterUserCommand command = new(
            Email: "test@example.com",
            FirstName: "John",
            LastName: "Doe",
            Password: "Password123!");

        User? capturedUser = null;

        _identityServiceMock
            .Setup(x => x.EmailExistsAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _identityServiceMock
            .Setup(x => x.CreateUserAsync(It.IsAny<User>(), command.Password, It.IsAny<CancellationToken>()))
            .ReturnsAsync(IdentityResult.Success)
            .Callback<User, string, CancellationToken>((user, _, _) => capturedUser = user);

        _identityServiceMock
            .Setup(x => x.GenerateEmailConfirmationTokenAsync(It.IsAny<User>()))
            .ReturnsAsync("confirmation-token");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        capturedUser.ShouldNotBeNull();
        capturedUser.Email.ShouldBe(command.Email);
        capturedUser.UserName.ShouldBe(command.Email);
        capturedUser.FirstName.ShouldBe(command.FirstName);
        capturedUser.LastName.ShouldBe(command.LastName);
        capturedUser.LockoutEnabled.ShouldBeTrue();
    }

    [Fact]
    public async Task Handle_WhenCancellationRequested_ShouldPassCancellationToken()
    {
        // Arrange
        RegisterUserCommand command = new(
            Email: "test@example.com",
            FirstName: "John",
            LastName: "Doe",
            Password: "Password123!");

        CancellationToken cancellationToken = new(true);

        _identityServiceMock
            .Setup(x => x.EmailExistsAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act & Assert
        await Should.ThrowAsync<OperationCanceledException>(async () =>
            await _handler.Handle(command, cancellationToken));
    }
}
