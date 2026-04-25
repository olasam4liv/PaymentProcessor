using Application.Abstractions.Messaging;
using Domain.Responses;

namespace Application.Payments.GetById;

public sealed record GetPaymentByIdQuery(Guid TransactionId) : IQuery<ProcessPaymentSuccessResponse>;
