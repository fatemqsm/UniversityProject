using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Domain;

public static class KnownTemplateFields
{
    public const string CategoryContract = "Contract";
    public const string CategoryParty = "Party";

    public const string StartDate = "StartDate";
    public const string EndDate = "EndDate";
    public const string ContractNumber = "ContractNumber";
    public const string RequesterName = "RequesterName";
    public const string RequesterPhone = "RequesterPhone";
    public const string RequesterEmail = "RequesterEmail";
    public const string RequesterNationalId = "RequesterNationalId";
    public const string TargetName = "TargetName";
    public const string TargetPhone = "TargetPhone";
    public const string TargetEmail = "TargetEmail";
    public const string TargetNationalId = "TargetNationalId";

    public sealed record Definition(
        string Key,
        TemplateFieldSource Source,
        TemplateFieldType FieldType,
        string Label,
        string Category = CategoryParty);

    public static readonly IReadOnlyList<Definition> All =
    [
        new(StartDate, TemplateFieldSource.System, TemplateFieldType.Date, "تاریخ شروع قرارداد", CategoryContract),
        new(EndDate, TemplateFieldSource.System, TemplateFieldType.Date, "تاریخ پایان قرارداد", CategoryContract),
        new(ContractNumber, TemplateFieldSource.System, TemplateFieldType.Text, "شماره قرارداد"),
        new(RequesterName, TemplateFieldSource.System, TemplateFieldType.Text, "نام متقاضی قرارداد"),
        new(RequesterPhone, TemplateFieldSource.System, TemplateFieldType.Text, "تلفن متقاضی قرارداد"),
        new(RequesterEmail, TemplateFieldSource.System, TemplateFieldType.Text, "ایمیل متقاضی قرارداد"),
        new(RequesterNationalId, TemplateFieldSource.System, TemplateFieldType.Text, "شناسه ملی متقاضی قرارداد"),
        new(TargetName, TemplateFieldSource.System, TemplateFieldType.Text, "نام طرف قرارداد"),
        new(TargetPhone, TemplateFieldSource.System, TemplateFieldType.Text, "تلفن طرف قرارداد"),
        new(TargetEmail, TemplateFieldSource.System, TemplateFieldType.Text, "ایمیل طرف قرارداد"),
        new(TargetNationalId, TemplateFieldSource.System, TemplateFieldType.Text, "شناسه ملی طرف قرارداد")
    ];

    public static bool TryGet(string? key, out Definition definition)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            definition = null!;
            return false;
        }

        foreach (var item in All)
        {
            if (item.Key.Equals(key.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                definition = item;
                return true;
            }
        }

        definition = null!;
        return false;
    }

    public static bool IsSystemKey(string? key)
        => TryGet(key, out var definition) && definition.Source == TemplateFieldSource.System;

    public static bool IsContractDateKey(string? key)
        => key is not null
           && (key.Equals(StartDate, StringComparison.OrdinalIgnoreCase)
               || key.Equals(EndDate, StringComparison.OrdinalIgnoreCase));

    public static string SampleValue(string key)
    {
        if (key.Equals(StartDate, StringComparison.OrdinalIgnoreCase))
            return "۱۴۰۵/۰۱/۰۱";
        if (key.Equals(EndDate, StringComparison.OrdinalIgnoreCase))
            return "۱۴۰۶/۰۱/۰۱";
        return key;
    }
}
