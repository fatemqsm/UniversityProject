using System.Globalization;
using ContractPlatform.Domain.Common;

namespace ContractPlatform.Domain.DomainServices;

public static class ContractDateRules
{
    public const string StoredFormat = "yyyy-MM-dd";

    public static string? Parse(string? value)
    {
        if (!TryParse(value, out var date))
            throw new DomainException("request.dates.invalid", "تاریخ نامعتبر است.");
        return date;
    }

    public static bool TryParse(string? value, out string? date)
    {
        date = null;
        if (string.IsNullOrWhiteSpace(value))
            return true;

        var text = ToAsciiDigits(value.Trim()).Replace('/', '-');
        var timeSep = text.IndexOfAny(['T', 't', ' ']);
        if (timeSep > 0)
            text = text[..timeSep];
        var parts = text.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length != 3)
            return false;
        if (!int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var year)
            || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var month)
            || !int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out var day))
            return false;
        if (year is < 1200 or > 1599 || month is < 1 or > 12 || day is < 1 or > 31)
            return false;

        date = $"{year:0000}-{month:00}-{day:00}";
        return true;
    }

    public static string? Format(string? value)
    {
        if (!TryParse(value, out var date))
            return null;
        return date;
    }

    public static string? FormatDisplay(string? value)
    {
        var stored = Format(value);
        return stored is null ? null : ToPersianDigits(stored.Replace('-', '/'));
    }

    public static void EnsureRange(string start, string end)
    {
        var from = Parse(start) ?? throw new DomainException("request.dates.required", "تاریخ شروع و پایان قرارداد الزامی است.");
        var to = Parse(end) ?? throw new DomainException("request.dates.required", "تاریخ شروع و پایان قرارداد الزامی است.");
        if (string.CompareOrdinal(from, to) > 0)
            throw new DomainException("request.dates.range", "تاریخ شروع نباید بعد از تاریخ پایان باشد.");
    }

    public static bool TryToGregorianDate(string? value, out DateTime date)
    {
        date = default;
        if (!TryParse(value, out var stored) || stored is null)
            return false;

        var parts = stored.Split('-');
        if (parts.Length != 3
            || !int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var year)
            || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var month)
            || !int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out var day))
            return false;

        try
        {
            date = new PersianCalendar().ToDateTime(year, month, day, 0, 0, 0, 0);
            return true;
        }
        catch (ArgumentOutOfRangeException)
        {
            return false;
        }
    }

    private static string ToAsciiDigits(string value)
    {
        var chars = value.ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            if (chars[i] is >= '۰' and <= '۹')
                chars[i] = (char)('0' + (chars[i] - '۰'));
            else if (chars[i] is >= '٠' and <= '٩')
                chars[i] = (char)('0' + (chars[i] - '٠'));
        }

        return new string(chars);
    }

    private static string ToPersianDigits(string value)
    {
        var chars = value.ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            if (chars[i] is >= '0' and <= '9')
                chars[i] = (char)('۰' + (chars[i] - '0'));
        }

        return new string(chars);
    }
}
