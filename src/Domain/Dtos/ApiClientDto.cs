namespace Domain.Dtos;
public class ApiClientDto(string Email, string Name):BaseEncryptedRequestDto
{
    public string Email { get; init; } = Email?.Trim() ?? string.Empty;
    public string Name { get; init; } = Name?.Trim() ?? string.Empty;
}
