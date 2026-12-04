using System.Text.RegularExpressions;
using ContractPlatform.Domain;

namespace ContractPlatform.Domain.DomainServices;

public static class TemplatePlaceholders
{
    public static readonly Regex Pattern = new(@"\{\{\s*([A-Za-z][A-Za-z0-9_]*)\s*\}\}", RegexOptions.Compiled);

    public static string Render(string? html, IReadOnlyDictionary<string, string>? values)
    {
        if (string.IsNullOrEmpty(html))
            return html ?? string.Empty;
        if (values is null || values.Count == 0)
            return html;

        return Pattern.Replace(html, match =>
        {
            var key = match.Groups[1].Value;
            if (TryGetValue(values, key, out var value) && !string.IsNullOrEmpty(value))
                return value;
            if (IsDeferred(key))
                return match.Value;
            return string.Empty;
        });
    }

    private static bool IsDeferred(string key)
        => key.Equals(KnownTemplateFields.ContractNumber, StringComparison.OrdinalIgnoreCase)
           || key.Equals("contract_number", StringComparison.OrdinalIgnoreCase)
           || KnownTemplateFields.IsContractDateKey(key);

    private static bool TryGetValue(IReadOnlyDictionary<string, string> values, string key, out string? value)
    {
        if (values.TryGetValue(key, out value))
            return true;
        foreach (var (candidate, mapped) in values)
        {
            if (candidate.Equals(key, StringComparison.OrdinalIgnoreCase))
            {
                value = mapped;
                return true;
            }
        }

        value = null;
        return false;
    }
}
