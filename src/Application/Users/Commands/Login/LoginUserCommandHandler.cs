using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using SharedKernel.Helper;
using SharedKernel;

namespace Application.Users.Login;

internal sealed class LoginUserCommandHandler(
    IIdentityService identityService,
    ITokenProvider tokenProvider) : ICommandHandler<LoginUserCommand, string>
{
        public async Task<Result<string>> Handle(LoginUserCommand command, CancellationToken cancellationToken)
     {
        User? user = await identityService.FindByEmailAsync(command.Email, cancellationToken).ConfigureAwait(false);

        if (user is null)
        {
                return Result.Failure<string>(
                ResponseMessageReader.GetMessage(ResponseStatusCode.UserNotFound.Value, "en"),
                ResponseStatusCode.UserNotFound.ResponseCode);
        }

        // Optional: Enforce email confirmation before allowing login
        // Uncomment the following block if you set options.SignIn.RequireConfirmedEmail = true
        // if (!user.EmailConfirmed)
        // {
        //     return Result.Failure<string>(
        //         "Please confirm your email before logging in. Check your inbox for the confirmation link.",
        //         ResponseStatusCode.ValidationError.ResponseCode);
        // }

        SignInResult result = await identityService.CheckPasswordSignInAsync(user, command.Password, true).ConfigureAwait(false);

        if (result.IsLockedOut)
        {
                return Result.Failure<string>(
                "Account locked due to repeated failed login attempts. Please try again later.",
                ResponseStatusCode.InvalidCredentials.ResponseCode);
        }

        if (!result.Succeeded)
        {
                return Result.Failure<string>(
                ResponseMessageReader.GetMessage(ResponseStatusCode.InvalidCredentials.Value, "en"),
                ResponseStatusCode.InvalidCredentials.ResponseCode);
        }

        string token = tokenProvider.Create(user);

          return Result.Success(
            token,
            ResponseMessageReader.GetMessage(ResponseStatusCode.Successful.Value, "en"));
    }
}
