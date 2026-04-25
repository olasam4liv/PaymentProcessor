using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using SharedKernel.ErrorEntity;

namespace SharedKernel.Utilities;

public static partial class ServiceHelper
{
    private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
    private static readonly JsonSerializerOptions JsonOptions =
    new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public static string GeneratePassword(int length)
    {
        var secret = new StringBuilder();
        while (length-- > 0)
        {
            secret.Append(Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)]);
        }
        return secret.ToString();
    }

    public static string GenerateSecretCode(int length)
    {
        if (length <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length), "Length must be greater than zero.");
        }

        var buffer = new StringBuilder(length);
        while (buffer.Length < length)
        {
            buffer.Append(Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)]);
        }

        return buffer.ToString();
    }

        /// <summary>
    /// Generates a URL-safe, cryptographically secure token using random bytes.
    /// </summary>
    /// <param name="byteLength">Number of random bytes to generate.</param>
    /// <returns>A Base64URL-encoded token without padding.</returns>
    public static string GenerateSecureToken(int byteLength)
    {
        if (byteLength <= 0)
        {
            throw new ArgumentException("Byte length must be greater than zero.", nameof(byteLength));
        }

        byte[] bytes = RandomNumberGenerator.GetBytes(byteLength);
        return Base64UrlEncode(bytes);
    }

    /// <summary>
    /// Generates a hex-encoded, cryptographically secure token using random bytes.
    /// </summary>
    /// <param name="byteLength">Number of random bytes to generate.</param>
    /// <returns>An uppercase hex string.</returns>
    public static string GenerateHexToken(int byteLength)
    {
        if (byteLength <= 0)
        {
            throw new ArgumentException("Byte length must be greater than zero.", nameof(byteLength));
        }

        byte[] bytes = RandomNumberGenerator.GetBytes(byteLength);
        return Convert.ToHexString(bytes).ToUpperInvariant();
    }

    private static string Base64UrlEncode(byte[] data)
    {
        return Convert.ToBase64String(data)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    public static bool IsBase64String(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var buffer = new Span<byte>(new byte[input.Length]);
        return Convert.TryFromBase64String(input, buffer, out _);
    }

    public static Task<T> DecryptRequest<T>(string requestData, string secretKey, string iv)
    {
        ArgumentNullException.ThrowIfNull(requestData);
        string decryptedRequest = AesEncryption.Decrypt(requestData, secretKey, iv);
        if (ContainsScriptTag(decryptedRequest))
        {
            throw new CustomException("Bad request");
        }

        T deserializedRequest = DeserializeFromJson<T>(decryptedRequest);

        return Task.FromResult(deserializedRequest); 
    }

    public static string SerializeAsJson<T>(T item) => JsonSerializer.Serialize(item, JsonOptions);

    public static T DeserializeFromJson<T>(string input) => JsonSerializer.Deserialize<T>(input, JsonOptions)!;

    public static string GenerateRandomNumber(int numbersOfDigit)
    {
        byte[] data = new byte[8];
        RandomNumberGenerator.Fill(data);
        long generatedValue = BitConverter.ToInt64(data, 0);
        string digitIdentifier = "1" + new string('0', numbersOfDigit);
        // Ensure the value is positive and within the desired range
        long randomNumber = Math.Abs(generatedValue % long.Parse(digitIdentifier, CultureInfo.InvariantCulture));
        return randomNumber.ToString($"D{numbersOfDigit}", CultureInfo.InvariantCulture);
    }

    public static int GenerateSecureRandomNumber(int maxValue, int minValue = 0)
    {
        if (minValue > maxValue)
        {
            throw new ArgumentOutOfRangeException(nameof(minValue), "minValue cannot be greater than maxValue.");
        }

        byte[] uint32Buffer = new byte[4];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(uint32Buffer);
        uint randomValue = BitConverter.ToUInt32(uint32Buffer, 0);
        return (int)(randomValue % (maxValue - minValue + 1)) + minValue;
    }

    public static string AesJsonEncryption(string plainText, string secretKey, string Iv)
    {   
        return AesEncryption.Encrypt(plainText, secretKey, Iv);
    }


    public static bool ContainsScriptTag(string input) =>
        !string.IsNullOrWhiteSpace(input) && CheckScript().IsMatch(input);

    [GeneratedRegex(@"<\s*script[^>]*>(.*?)<\s*/\s*script\s*>", RegexOptions.IgnoreCase)]
    private static partial Regex CheckScript();

    public static string MaskSensitiveInfo(string? input)
    {
        input ??= string.Empty;
        input = MaskBVN().Replace(input, "*******");
        input = MaskDateOfBirth().Replace(input, "*******");
        input = NIN().Replace(input, "*******");
        input = MaskPassword().Replace(input, "*******");
        //[GeneratedRegex(@"(?<=\\?""bvn\\?\"":\\?"")[\d]+(?=\\?"")", RegexOptions.IgnoreCase)]
        return input;
    }

    [GeneratedRegex(@"(?<=""bvn"":\s*"")[^""]+", RegexOptions.IgnoreCase)]
    private static partial Regex MaskBVN();
    
    [GeneratedRegex(@"(?<=""dateOfBirth"":\s*"")[^""]+", RegexOptions.IgnoreCase)]
    private static partial Regex MaskDateOfBirth();
    
    [GeneratedRegex(@"(?<=""password"":\s*"")[^""]+", RegexOptions.IgnoreCase)]
    private static partial Regex MaskPassword();
    
    [GeneratedRegex(@"(?<=""nin"":\s*"")[^""]+", RegexOptions.IgnoreCase)]
    private static partial Regex NIN();
}
