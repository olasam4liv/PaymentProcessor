using Application.Abstractions.Messaging;
using Application.Payments.GetList;
using Asp.Versioning;
using Domain.Responses;
using Microsoft.OpenApi.Models;
using SharedKernel;

namespace Web.Api.Endpoints.Payments;

internal sealed class GetList : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("payments", async (
            int? pageNumber,
            int? pageSize,
            IQueryHandler<GetPaymentsQuery, PaginatedPaymentsResponse> handler,
            CancellationToken cancellationToken) =>
        {
            int requestedPageNumber = pageNumber ?? 1;
            int requestedPageSize = pageSize ?? 20;

            Result<PaginatedPaymentsResponse> result =
                await handler.Handle(new GetPaymentsQuery(requestedPageNumber, requestedPageSize), cancellationToken);

            if (result.IsSuccess && result.Data is not null)
            {
                return Results.Ok(result.Data);
            }

            var failure = new ProcessPaymentFailureResponse
            {
                ErrorCode = result.ResponseCode,
                Message = string.IsNullOrWhiteSpace(result.Message) ? "Temporary service failure" : result.Message
            };

            return Results.BadRequest(failure);
        })
        .MapToApiVersion(new ApiVersion(1, 0))
        .WithTags(Tags.Payments)
        .AllowAnonymous()
        .Produces<PaginatedPaymentsResponse>(StatusCodes.Status200OK)
        .Produces<ProcessPaymentFailureResponse>(StatusCodes.Status400BadRequest)
        .WithOpenApi(operation => new OpenApiOperation(operation)
        {
            Summary = "Get paginated payments",
            Description = "Returns a paginated list of payments with both transaction id and reference id."
        });
    }
}
