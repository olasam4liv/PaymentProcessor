using Application.Abstractions.Messaging;
using Application.Interfaces;
using SharedKernel;

namespace Application.Encryption.Encrypt;

internal sealed class EncryptDataCommandHandler(IEncryptionService encryptionService)
    : ICommandHandler<EncryptDataCommand, string>
{
    public async Task<Result<string>> Handle(EncryptDataCommand command, CancellationToken cancellationToken)
    {
        return await encryptionService.EncryptAsync(command.Payload, command.ClientId, cancellationToken).ConfigureAwait(false);
    }
}
