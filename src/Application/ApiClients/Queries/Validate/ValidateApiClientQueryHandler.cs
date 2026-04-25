namespace Application.ApiClients.Queries.Validate;

internal sealed class ValidateApiClientQueryHandler(IAuthService authService)
    : IQueryHandler<ValidateApiClientQuery, bool>
{
    public async Task<Result<bool>> Handle(ValidateApiClientQuery query, CancellationToken cancellationToken)
    {
        bool response = await authService.ValidateClientAsync(query.ClientKey, cancellationToken).ConfigureAwait(false);
        return Result.Success(response);
    }
}
