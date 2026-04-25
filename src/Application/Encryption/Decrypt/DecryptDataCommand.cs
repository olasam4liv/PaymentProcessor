using Application.Abstractions.Messaging;

namespace Application.Encryption.Decrypt;

public sealed record DecryptDataCommand(string EncryptedData, string ClientId) : ICommand<string>;
