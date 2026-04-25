namespace Application.ApiClients.Commands.Revoke;

internal sealed class RevokeApiClientCommandHandler(IAuthService authService)
    : ICommandHandler<RevokeApiClientCommand, bool>
{
    public async Task<Result<bool>> Handle(RevokeApiClientCommand command, CancellationToken cancellationToken)
    {
        return await authService.RevokeClientKeyAsync(command.ClientKey, cancellationToken).ConfigureAwait(false);
    }
}
