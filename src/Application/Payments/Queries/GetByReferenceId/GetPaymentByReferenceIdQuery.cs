using Application.Abstractions.Messaging;
using Domain.Responses;

namespace Application.Payments.GetByReferenceId;

public sealed record GetPaymentByReferenceIdQuery(string ReferenceId) : IQuery<ProcessPaymentSuccessResponse>;
