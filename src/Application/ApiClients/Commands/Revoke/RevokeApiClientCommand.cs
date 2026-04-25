
namespace Application.ApiClients.Commands.Revoke;

public sealed record RevokeApiClientCommand(string ClientKey) : ICommand<bool>;
