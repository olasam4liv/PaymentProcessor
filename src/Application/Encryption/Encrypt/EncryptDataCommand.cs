using System.Text.Json;
using Application.Abstractions.Messaging;

namespace Application.Encryption.Encrypt;

public sealed record EncryptDataCommand(JsonElement Payload, string ClientId) : ICommand<string>;
