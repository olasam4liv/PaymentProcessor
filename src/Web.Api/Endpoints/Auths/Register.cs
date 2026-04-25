
namespace Web.Api.Endpoints.Users;

/// <summary>
/// Maps the POST users/register endpoint to create a new user account.
/// </summary>
internal sealed class Register : IEndpoint
{
    /// <summary>
    /// Registration payload containing user identity and password.
    /// </summary>
    ///public sealed record Request(string Email, string FirstName, string LastName, string Password);

    /// <summary>
    /// Registers the endpoint and returns 200 with a ResponseModel on success or 400 on failure.
    /// </summary>
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost($"{Tags.Auth}/register", async (
            RegisterDto request,
            IResponseCommandHandler<RegisterUserCommand, UserResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new RegisterUserCommand(request.Email, request.FirstName, request.LastName, request.Password);
            Result<UserResponse> result = await handler.Handle(command, cancellationToken);

            return Results.Ok(result);
        })
        .AddEndpointFilter<DecryptRequestDataEndpointFilter<RegisterDto>>()
        .AllowAnonymous()
        .MapToApiVersion(new ApiVersion(1, 0))
        .WithTags(Tags.Auth)
        .Produces<Result<UserResponse>>(StatusCodes.Status200OK) 
        .Produces<Result<UserResponse>>(StatusCodes.Status400BadRequest)
        .WithOpenApi(operation => new OpenApiOperation(operation)
        {
            Summary = "Register a new user",
            Description = "Creates a new user and returns a ResponseModel containing user details on success or validation errors on failure. An activation email will be sent to confirm the email address before the user can log in."
        });
    }
}
