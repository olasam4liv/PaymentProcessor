using System.Text;
using System.Text.Json;
using SharedKernel.Model;

namespace SharedKernel.MessageReader;

public static class ResponseMessageReader
{
    public static string GetMessage(string tag, string? language = null)
    {
        language = string.IsNullOrEmpty(language) ? "en" : language;
        return LoadMessages(tag, language, "ResponseMessages").Message;
    }

    public static LanguageModel LoadMessages(string tag, string language, string fileName, string? type = default)
    {
        string filePath = Path.Combine("Resources", $"{fileName}.json");
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Message resource file not found: {filePath}");
        }
        string jsonString = File.ReadAllText(filePath, Encoding.UTF8);
        List<MessageModel>? messageResources = JsonSerializer.Deserialize<List<MessageModel>>(jsonString)
            ?? throw new InvalidOperationException($"Message resource file loaded but deserialized to null: {filePath}");
        // Filter out any null entries to avoid NullReferenceException
        messageResources = messageResources.Where(m => m != null && m.Tag != null).ToList();

        MessageModel? messages = messageResources.Find(m => m != null && m.Tag != null && m.Tag.ToUpperInvariant().Equals(tag.ToUpperInvariant(), StringComparison.Ordinal));
        if (messages == null)
        {
            return LoadMessages("PROCESS_ERROR", language, "ResponseMessages");
        }

        LanguageModel? message = type == null
            ? messages.Languages.FirstOrDefault(l => l.Language.ToUpperInvariant().Equals(language.ToUpperInvariant(), StringComparison.Ordinal))
            : messages.Languages.FirstOrDefault(l =>
                l.Language.ToUpperInvariant().Equals(language.ToUpperInvariant(), StringComparison.Ordinal)
                && l.MessageType == type);
                
        if (message == null)
        {
            return LoadMessages("PROCESS_ERROR", language, "ResponseMessages");
        }
        
        return message;
    }
}