using Application.Abstractions.Messaging;
using Application.Payments.GetById;
using Asp.Versioning;
using Domain.Responses;
using Microsoft.OpenApi.Models;
using SharedKernel;

namespace Web.Api.Endpoints.Payments;

internal sealed class GetByTransactionId : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("payments/{transactionId:guid}", async (
            Guid transactionId,
            IQueryHandler<GetPaymentByIdQuery, ProcessPaymentSuccessResponse> handler,
            CancellationToken cancellationToken) =>
        {
            Result<ProcessPaymentSuccessResponse> result = await handler.Handle(new GetPaymentByIdQuery(transactionId), cancellationToken);

            if (result.IsSuccess && result.Data is not null)
            {
                return Results.Ok(result.Data);
            }

            var failure = new ProcessPaymentFailureResponse
            {
                ErrorCode = result.ResponseCode,
                Message = string.IsNullOrWhiteSpace(result.Message) ? "Temporary service failure" : result.Message
            };

            return result.ResponseCode == ResponseStatusCode.ResourceNotFoundError.ResponseCode
                ? Results.NotFound(failure)
                : Results.BadRequest(failure);
        })
        .MapToApiVersion(new ApiVersion(1, 0))
        .WithTags(Tags.Payments)
        .AllowAnonymous()
        .Produces<ProcessPaymentSuccessResponse>(StatusCodes.Status200OK)
        .Produces<ProcessPaymentFailureResponse>(StatusCodes.Status404NotFound)
        .Produces<ProcessPaymentFailureResponse>(StatusCodes.Status400BadRequest)
        .WithOpenApi(operation => new OpenApiOperation(operation)
        {
            Summary = "Get payment transaction",
            Description = "Retrieves a payment transaction by transaction id."
        });
    }
}
