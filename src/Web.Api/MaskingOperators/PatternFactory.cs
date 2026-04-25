
using System.Text.RegularExpressions;

namespace Web.Api.MaskingOperators;

public static class PatternFactory
{
    public static string GetPattern(IConfiguration configuration, string configSection)
    {
        string patterns = string.Empty;
        List<string>? properties = configuration.GetSection(configSection).Get<List<string>>();
        if (properties == null || properties.Count == 0)
        {
            return string.Empty;
        }
            
        foreach (string item in properties)
        {
            if (string.IsNullOrWhiteSpace(item))
            {
                continue;
            }

            string escapedProperty = Regex.Escape(item.Trim());
            string pattern = $"(\"(?i:{escapedProperty})\"\\s*:\\s*\"([^\"]*)\")";
            patterns = string.IsNullOrEmpty(patterns)
                ? pattern
                : $"{patterns}|{pattern}";
        }
        return patterns;
    }
}