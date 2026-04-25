using Application.Abstractions.Messaging;
using Domain.Responses;

namespace Application.Payments.GetList;

public sealed record GetPaymentsQuery(int PageNumber, int PageSize) : IQuery<PaginatedPaymentsResponse>;
