using SharedKernel;

namespace Application.Authentication.Clients;

public static class ApiClientErrors
{
    public static readonly AppError RequestCancelled = AppError.Failure("ApiClients.RequestCancelled", "Request was cancelled.");

    public static readonly AppError InvalidEmail = AppError.Failure("ApiClients.InvalidEmail", "Invalid email format.");

    public static readonly AppError InvalidName = AppError.Failure("ApiClients.InvalidName", "Name must be at least 3 characters long.");

    public static readonly AppError AlreadyExists = AppError.Conflict("ApiClients.AlreadyExists", "Client already exists.");

    public static readonly AppError InvalidCredentials = AppError.Failure("ApiClients.InvalidCredentials", "Invalid client credentials.");
}
