namespace Application.ApiClients.Commands.Profile;

public sealed record GetApiClientProfileQuery(string ClientKey) : IQuery<GetApiClientResponse>;
