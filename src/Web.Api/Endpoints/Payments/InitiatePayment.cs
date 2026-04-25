using Application.Abstractions.Messaging;
using Application.Payments.Process;
using Asp.Versioning;
using Domain.Dtos;
using Domain.Responses;
using Microsoft.OpenApi.Models;
using SharedKernel;

namespace Web.Api.Endpoints.Payments;

internal sealed class InitiatePayment : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("payments/initiate", HandleAsync)
            .AddEndpointFilter<DecryptRequestDataEndpointFilter<ProcessPaymentDto>>()
            .AddEndpointFilter<ValidationEndpointFilter<ProcessPaymentDto>>()
            .AllowAnonymous()
            .MapToApiVersion(new ApiVersion(1, 0))
            .WithTags(Tags.Payments)
            .Produces<ProcessPaymentSuccessResponse>(StatusCodes.Status200OK)
            .Produces<ProcessPaymentFailureResponse>(StatusCodes.Status400BadRequest)
            .Produces<ProcessPaymentFailureResponse>(StatusCodes.Status503ServiceUnavailable)
            .WithOpenApi(operation => new OpenApiOperation(operation)
            {
                Summary = "Process payment",
                Description = "Accepts a payment request, encrypts sensitive account data, stores the transaction and returns a secure response."
            });

        // Assignment compatibility endpoint without API version in URL
        app.MapPost("/api/payments", HandleAsync)
            .AddEndpointFilter<DecryptRequestDataEndpointFilter<ProcessPaymentDto>>()
            .AddEndpointFilter<ValidationEndpointFilter<ProcessPaymentDto>>()
            .WithTags(Tags.Payments)
            .AllowAnonymous();
    }

    private static async Task<IResult> HandleAsync(
        ProcessPaymentDto request,
        ICommandHandler<ProcessPaymentCommand, ProcessPaymentResponse> handler,
        CancellationToken cancellationToken)
    {
        var command = new ProcessPaymentCommand
        {
            AccountNumber = request.AccountNumber,
            Amount = request.Amount,
            Currency = request.Currency,
            Reference = request.Reference
        };

        Result<ProcessPaymentResponse> result = await handler.Handle(command, cancellationToken);

        if (result.IsSuccess && result.Data is not null)
        {
            return Results.Ok(new ProcessPaymentSuccessResponse
            {
                TransactionId = result.Data.TransactionId,
                Status = result.Data.Status,
                Message = result.Data.Message
            });
        }

        var failure = new ProcessPaymentFailureResponse
        {
            ErrorCode = string.IsNullOrWhiteSpace(result.ResponseCode) ? "ENCRYPTION_TIMEOUT" : result.ResponseCode,
            Message = string.IsNullOrWhiteSpace(result.Message) ? "Temporary service failure" : result.Message
        };

        if (failure.ErrorCode == "ENCRYPTION_TIMEOUT")
        {
            return Results.Json(failure, statusCode: StatusCodes.Status503ServiceUnavailable);
        }

        return Results.BadRequest(failure);
    }
}
