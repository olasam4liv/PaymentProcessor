namespace Application.ApiClients.Commands.Profile;

internal sealed class GetApiClientProfileQueryHandler(IAuthService authService)
    : IQueryHandler<GetApiClientProfileQuery, GetApiClientResponse>
{
    public async Task<Result<GetApiClientResponse>> Handle(GetApiClientProfileQuery query, CancellationToken cancellationToken)
    {
        return await authService.GetClientByKeyAsync(query.ClientKey, cancellationToken).ConfigureAwait(false);
    }
}
