

namespace Application.ApiClients.Commands.Register;

public sealed record RegisterApiClientCommand(string Email, string Name) : ICommand<CreateApiClientResponse>;
