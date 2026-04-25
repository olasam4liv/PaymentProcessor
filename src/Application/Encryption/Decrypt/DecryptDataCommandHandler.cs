using Application.Abstractions.Messaging;
using Application.Interfaces;
using SharedKernel;

namespace Application.Encryption.Decrypt;

internal sealed class DecryptDataCommandHandler(IEncryptionService encryptionService)
    : ICommandHandler<DecryptDataCommand, string>
{
    public async Task<Result<string>> Handle(DecryptDataCommand command, CancellationToken cancellationToken)
    {
        return await encryptionService.DecryptAsync(command.EncryptedData, command.ClientId, cancellationToken).ConfigureAwait(false);
    }
}
