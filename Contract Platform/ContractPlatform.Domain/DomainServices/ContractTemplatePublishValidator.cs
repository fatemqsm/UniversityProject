using System.Text.Json;
using System.Text.RegularExpressions;
using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Domain.DomainServices;

public static class ContractTemplatePublishValidator
{
    private static readonly Regex FieldKeyPattern = new("^[A-Za-z][A-Za-z0-9_]*$", RegexOptions.Compiled);

    public static void EnsureFieldKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key) || !FieldKeyPattern.IsMatch(key.Trim()))
            throw new DomainException("template.field.key.invalid", "کلید فیلد باید با حرف شروع شود و فقط شامل حروف، عدد و زیرخط باشد.");
    }

    public static IReadOnlyList<string> ExtractPlaceholders(string? contentHtml)
    {
        if (string.IsNullOrWhiteSpace(contentHtml))
            return [];

        return TemplatePlaceholders.Pattern.Matches(contentHtml)
            .Select(m => m.Groups[1].Value)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static IReadOnlyList<string> Validate(ContractTemplateVersion version)
    {
        var errors = new List<string>();
        if (version.Steps.Count == 0)
            errors.Add("حداقل یک مرحله برای قالب لازم است.");

        var fields = version.Fields.Where(f => f.IsActive).ToList();
        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var field in fields)
        {
            if (!keys.Add(field.Key))
                errors.Add($"کلید فیلد تکراری است: {field.Key}");

            if (field.FieldType is TemplateFieldType.Select or TemplateFieldType.MultiSelect)
            {
                if (!HasOptions(field.OptionsJson))
                    errors.Add($"فیلد {field.Key} باید حداقل یک گزینه داشته باشد.");
            }

            if (field.Source == TemplateFieldSource.System)
            {
                if (field.Editable)
                    errors.Add($"فیلد {field.Key} با منبع سیستمی نباید قابل ویرایش باشد.");
                if (!ContractPlatform.Domain.KnownTemplateFields.TryGet(field.Key, out var knownSystem)
                    || knownSystem.Source != TemplateFieldSource.System)
                    errors.Add($"فیلد {field.Key} باید از فهرست فیلدهای سیستم انتخاب شود.");
                else if (field.FieldType != knownSystem.FieldType)
                    errors.Add($"نوع فیلد {field.Key} باید {knownSystem.FieldType} باشد.");
            }
            else if (ContractPlatform.Domain.KnownTemplateFields.TryGet(field.Key, out var known) && field.Source != known.Source)
                errors.Add($"منبع فیلد {field.Key} باید {known.Source} باشد.");
        }

        var definedKeys = keys;
        foreach (var placeholder in ExtractPlaceholders(version.ContentHtml))
        {
            if (!definedKeys.Contains(placeholder))
                errors.Add($"متغیر تعریف‌نشده در متن قرارداد: {{{{{placeholder}}}}}");
        }

        return errors;
    }

    public static void EnsureCanPublish(ContractTemplateVersion version)
    {
        var errors = Validate(version);
        if (errors.Count > 0)
            throw new DomainException("template.publish.invalid", string.Join(" ", errors));
    }

    private static bool HasOptions(string? optionsJson)
    {
        if (string.IsNullOrWhiteSpace(optionsJson))
            return false;

        try
        {
            using var doc = JsonDocument.Parse(optionsJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Array || doc.RootElement.GetArrayLength() == 0)
                return false;

            foreach (var item in doc.RootElement.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object)
                    return false;
                if (!item.TryGetProperty("value", out var value) ||
                    value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined ||
                    (value.ValueKind == JsonValueKind.String && string.IsNullOrWhiteSpace(value.GetString())))
                    return false;
            }

            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
