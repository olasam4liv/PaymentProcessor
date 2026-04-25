namespace Application.ApiClients.Queries.Validate;

public sealed record ValidateApiClientQuery(string ClientKey) : IQuery<bool>;
