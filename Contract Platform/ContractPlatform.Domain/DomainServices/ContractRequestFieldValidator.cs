using System.Globalization;
using System.Text.Json;
using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Domain.DomainServices;

public static class ContractRequestFieldValidator
{
    public static string? NormalizeAndValidate(ContractTemplateField field, string? rawValue, bool enforceRequired)
    {
        var value = string.IsNullOrWhiteSpace(rawValue) ? null : rawValue.Trim();
        if (value is null)
        {
            if (enforceRequired && field.Required && field.Source == TemplateFieldSource.UserInput)
                throw new DomainException("request.field.required", $"فیلد «{field.Label}» الزامی است.");
            return null;
        }

        return field.FieldType switch
        {
            TemplateFieldType.Number => ValidateNumber(field, value, integer: true),
            TemplateFieldType.Decimal or TemplateFieldType.Currency or TemplateFieldType.Percentage
                => ValidateNumber(field, value, integer: false),
            TemplateFieldType.Boolean => ValidateBoolean(value),
            TemplateFieldType.Date => ValidateDate(value, withTime: false),
            TemplateFieldType.DateTime => ValidateDate(value, withTime: true),
            TemplateFieldType.Select => ValidateSelect(field, value, multi: false),
            TemplateFieldType.MultiSelect => ValidateSelect(field, value, multi: true),
            TemplateFieldType.Text or TemplateFieldType.TextArea => value,
            TemplateFieldType.File => ValidateFile(field, value),
            _ => value
        };
    }

    private static string ValidateBoolean(string value)
    {
        if (bool.TryParse(value, out var parsed))
            return parsed ? "true" : "false";
        if (value is "1" or "yes" or "on")
            return "true";
        if (value is "0" or "no" or "off")
            return "false";
        throw new DomainException("request.field.boolean", "مقدار بولی نامعتبر است.");
    }

    private static string ValidateDate(string value, bool withTime)
    {
        var formats = withTime
            ? new[]
            {
                "o",
                "yyyy-MM-ddTHH:mm:ss",
                "yyyy-MM-ddTHH:mm",
                "yyyy-MM-ddTHH:mm:ss.FFFFFFF",
                "yyyy-MM-ddTHH:mm:ssK",
                "yyyy-MM-ddTHH:mm:ss.FFFFFFFK",
                "yyyy-MM-dd HH:mm",
                "yyyy-MM-dd HH:mm:ss"
            }
            : new[] { "yyyy-MM-dd" };
        var styles = withTime
            ? DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.RoundtripKind
            : DateTimeStyles.None;
        if (DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture, styles, out _))
            return value;
        throw new DomainException("request.field.date", "تاریخ نامعتبر است.");
    }

    private static string ValidateNumber(ContractTemplateField field, string value, bool integer)
    {
        if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var number))
            throw new DomainException("request.field.number", $"مقدار فیلد «{field.Label}» باید عددی باشد.");
        if (integer && number != decimal.Truncate(number))
            throw new DomainException("request.field.integer", $"مقدار فیلد «{field.Label}» باید عدد صحیح باشد.");

        var min = GetJsonNumber(field.ValidationJson, "min");
        var max = GetJsonNumber(field.ValidationJson, "max");
        if (field.FieldType == TemplateFieldType.Percentage)
        {
            min ??= 0;
            max ??= 100;
        }

        if (min is not null && number < min)
            throw new DomainException("request.field.min", $"مقدار فیلد «{field.Label}» نباید کمتر از {min} باشد.");
        if (max is not null && number > max)
            throw new DomainException("request.field.max", $"مقدار فیلد «{field.Label}» نباید بیشتر از {max} باشد.");

        return integer
            ? decimal.Truncate(number).ToString(CultureInfo.InvariantCulture)
            : number.ToString(CultureInfo.InvariantCulture);
    }

    private static string ValidateSelect(ContractTemplateField field, string value, bool multi)
    {
        var allowed = ReadOptionValues(field.OptionsJson);
        if (allowed.Count == 0)
            throw new DomainException("request.field.options", $"گزینه‌های فیلد «{field.Label}» نامعتبر است.");

        if (!multi)
        {
            if (!allowed.Contains(value))
                throw new DomainException("request.field.option", $"مقدار فیلد «{field.Label}» در گزینه‌ها نیست.");
            return value;
        }

        string[] items;
        try
        {
            items = value.StartsWith('[')
                ? JsonSerializer.Deserialize<string[]>(value) ?? []
                : value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        }
        catch (JsonException)
        {
            throw new DomainException("request.field.multiselect", $"مقدار فیلد «{field.Label}» نامعتبر است.");
        }

        foreach (var item in items)
        {
            if (!allowed.Contains(item))
                throw new DomainException("request.field.option", $"مقدار فیلد «{field.Label}» در گزینه‌ها نیست.");
        }

        return JsonSerializer.Serialize(items);
    }

    private static string ValidateFile(ContractTemplateField field, string value)
    {
        var fileName = ExtractFileName(value);
        var slash = Math.Max(fileName.LastIndexOf('/'), fileName.LastIndexOf('\\'));
        fileName = slash >= 0 ? fileName[(slash + 1)..] : fileName;
        var dot = fileName.LastIndexOf('.');
        if (dot < 0 || dot == fileName.Length - 1)
            throw new DomainException("request.field.file", $"فیلد «{field.Label}» باید تصویر یا PDF باشد.");

        var ext = fileName[dot..].ToLowerInvariant();
        if (ext is not (".pdf" or ".jpg" or ".jpeg" or ".png" or ".gif" or ".webp"))
            throw new DomainException("request.field.file", $"فیلد «{field.Label}» فقط تصویر یا PDF می‌پذیرد.");

        return value.Trim();
    }

    private static string ExtractFileName(string value)
    {
        var trimmed = value.Trim().Trim('"');
        if (trimmed.StartsWith('{'))
        {
            try
            {
                using var doc = JsonDocument.Parse(trimmed);
                if (doc.RootElement.TryGetProperty("fileName", out var name) && name.ValueKind == JsonValueKind.String)
                    return name.GetString() ?? trimmed;
            }
            catch (JsonException)
            {
                return trimmed;
            }
        }

        return trimmed;
    }

    private static HashSet<string> ReadOptionValues(string? optionsJson)
    {
        var set = new HashSet<string>(StringComparer.Ordinal);
        if (string.IsNullOrWhiteSpace(optionsJson))
            return set;
        try
        {
            using var doc = JsonDocument.Parse(optionsJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Array)
                return set;
            foreach (var item in doc.RootElement.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.Object && item.TryGetProperty("value", out var value))
                    set.Add(value.ToString());
            }
        }
        catch (JsonException)
        {
            return set;
        }

        return set;
    }

    private static decimal? GetJsonNumber(string? json, string property)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind == JsonValueKind.Object &&
                doc.RootElement.TryGetProperty(property, out var value) &&
                value.TryGetDecimal(out var number))
                return number;
        }
        catch (JsonException)
        {
            return null;
        }

        return null;
    }
}
