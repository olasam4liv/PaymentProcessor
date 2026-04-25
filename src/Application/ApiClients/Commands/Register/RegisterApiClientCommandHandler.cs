namespace Application.ApiClients.Commands.Register;

internal sealed class RegisterApiClientCommandHandler(IAuthService authService)
    : ICommandHandler<RegisterApiClientCommand, CreateApiClientResponse>
{
    public async Task<Result<CreateApiClientResponse>> Handle(RegisterApiClientCommand command, CancellationToken cancellationToken)
    {
        var payload = new RegisterApiClientCommand(command.Email, command.Name);
        return await authService.RegisterClientAsync(payload, cancellationToken).ConfigureAwait(false);
    }
}
