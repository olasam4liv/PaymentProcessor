using Application.Abstractions.Messaging;
using Application.Users.GetById;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;
using Microsoft.OpenApi.Models;

namespace Web.Api.Endpoints.Users;

/// <summary>
/// Retrieves a specific user's information by ID.
/// </summary>
internal sealed class GetById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet($"{Tags.Users}/{{userId}}", async (
            Guid userId,
            IQueryHandler<GetUserByIdQuery, UserResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetUserByIdQuery(userId);

            Result<UserResponse> result = await handler.Handle(query, cancellationToken);

            return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
        })
        .HasPermission(Permissions.UsersAccess)
        .WithTags(Tags.Users)
        .Produces<Result<UserResponse>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .WithOpenApi(operation => new OpenApiOperation(operation)
        {
            Summary = "Get user by ID",
            Description = "Retrieves detailed information about a specific user. Requires users:access permission. Returns 200 OK with user details on success or 400 Bad Request if the user is not found."
        });
    }
}
