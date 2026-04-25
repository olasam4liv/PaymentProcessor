


using Application.ApiClients.Commands.Register;

namespace Application.Abstractions.Authentication;

public interface IAuthService
{
    Task<Result<CreateApiClientResponse>> RegisterClientAsync(RegisterApiClientCommand payload, CancellationToken cancellationToken);

    Task<Result<bool>> RevokeClientKeyAsync(string clientKey, CancellationToken cancellationToken);

    Task<bool> ValidateClientAsync(string clientKey, CancellationToken cancellationToken);

    Task<Result<GetApiClientResponse>> GetClientByKeyAsync(string clientKey, CancellationToken cancellationToken);
}
