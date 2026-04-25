using System.Linq;
using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Users.GetById;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using SharedKernel;
using SharedKernel.Helper;

namespace Application.Users.Register;

internal sealed class RegisterUserCommandHandler(
    IIdentityService identityService)
    : IResponseCommandHandler<RegisterUserCommand, UserResponse>
{
    public async Task<Result<UserResponse>> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (await identityService.EmailExistsAsync(command.Email, cancellationToken).ConfigureAwait(false))
        {
            return Result.Failure<UserResponse>(
                new UserResponse(),
                ResponseMessageReader.GetMessage(ResponseStatusCode.EmailAlreadyExist.Value, "en"),
                ResponseStatusCode.EmailAlreadyExist.ResponseCode);
        }

        var user = new User
        {
            Email = command.Email,
            UserName = command.Email,
            FirstName = command.FirstName,
            LastName = command.LastName,
            LockoutEnabled = true
        };

        IdentityResult result = await identityService.CreateUserAsync(user, command.Password, cancellationToken).ConfigureAwait(false);

        if (!result.Succeeded)
        {
            string errors = string.Join("; ", result.Errors.Select(e => e.Description));

            return Result.Failure<UserResponse>(
                new UserResponse(),
                errors,
                ResponseStatusCode.ValidationError.ResponseCode);
        }

        var response = new UserResponse
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FirstName = user.FirstName,
            LastName = user.LastName
        };

        return Result.Success(
            response,
            ResponseMessageReader.GetMessage(ResponseStatusCode.Successful.Value, "en"));
    }
}
