using ContractPlatform.Domain;
using ContractPlatform.Domain.DomainServices;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Application.Features.ContractRequests;

internal static class TemplateFieldPopulator
{
    public static string? Resolve(
        ContractTemplateField field,
        Party requester,
        Party target,
        string? contractNumber,
        string? contractType = null,
        string? startDate = null,
        string? endDate = null)
    {
        if (field.Source == TemplateFieldSource.UserInput)
            return field.DefaultValue;

        return ResolveKey(field.Key, requester, target, contractNumber, contractType, startDate, endDate)
            ?? field.DefaultValue;
    }

    public static Dictionary<string, string> RenderMap(
        ContractTemplateVersion version,
        IReadOnlyDictionary<string, string> stored,
        Party requester,
        Party target,
        string? contractNumber,
        string? contractType = null,
        string? startDate = null,
        string? endDate = null)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var definition in KnownTemplateFields.All)
        {
            var value = ResolveKey(definition.Key, requester, target, contractNumber, contractType, startDate, endDate);
            if (!string.IsNullOrWhiteSpace(value))
                map[definition.Key] = value;
        }

        foreach (var field in version.Fields.Where(f => f.IsActive))
        {
            if (field.Source == TemplateFieldSource.UserInput)
            {
                if (stored.TryGetValue(field.Key, out var value))
                    map[field.Key] = value;
                else
                    map[field.Key] = field.DefaultValue ?? string.Empty;
            }
            else
            {
                var resolved = Resolve(field, requester, target, contractNumber, contractType, startDate, endDate);
                if (!string.IsNullOrWhiteSpace(resolved))
                    map[field.Key] = resolved;
            }
        }

        foreach (var (key, value) in stored)
        {
            if (!string.IsNullOrWhiteSpace(value))
                map.TryAdd(key, value);
        }

        return map;
    }

    public static string FillPlaceholders(
        string html,
        ContractTemplateVersion? version,
        IReadOnlyDictionary<string, string> stored,
        Party requester,
        Party target,
        string? contractNumber,
        string? contractType,
        string? startDate = null,
        string? endDate = null)
    {
        var map = version is null
            ? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            : RenderMap(version, stored, requester, target, contractNumber, contractType, startDate, endDate);
        if (!string.IsNullOrWhiteSpace(contractNumber))
            map[KnownTemplateFields.ContractNumber] = contractNumber.Trim();
        if (!string.IsNullOrWhiteSpace(contractType))
            map.TryAdd("ContractType", contractType);
        ApplyContractDates(map, startDate, endDate);
        return ContractPlatform.Domain.DomainServices.TemplatePlaceholders.Render(html, map);
    }

    private static string? ResolveKey(
        string key,
        Party requester,
        Party target,
        string? contractNumber,
        string? contractType,
        string? startDate = null,
        string? endDate = null)
    {
        if (key.Equals(KnownTemplateFields.StartDate, StringComparison.OrdinalIgnoreCase))
            return ContractDateRules.FormatDisplay(startDate);
        if (key.Equals(KnownTemplateFields.EndDate, StringComparison.OrdinalIgnoreCase))
            return ContractDateRules.FormatDisplay(endDate);

        if (key.Equals(KnownTemplateFields.ContractNumber, StringComparison.OrdinalIgnoreCase) ||
            key.Equals("contract_number", StringComparison.OrdinalIgnoreCase))
            return NullIfEmpty(contractNumber);

        if (key.Equals(KnownTemplateFields.RequesterName, StringComparison.OrdinalIgnoreCase))
            return PartyDisplayName(requester);
        if (key.Equals(KnownTemplateFields.RequesterPhone, StringComparison.OrdinalIgnoreCase))
            return NullIfEmpty(requester.Phone);
        if (key.Equals(KnownTemplateFields.RequesterEmail, StringComparison.OrdinalIgnoreCase))
            return PartyEmail(requester);
        if (key.Equals(KnownTemplateFields.RequesterNationalId, StringComparison.OrdinalIgnoreCase))
            return PartyNationalId(requester);

        if (key.Equals(KnownTemplateFields.TargetName, StringComparison.OrdinalIgnoreCase))
            return PartyDisplayName(target);
        if (key.Equals(KnownTemplateFields.TargetPhone, StringComparison.OrdinalIgnoreCase))
            return NullIfEmpty(target.Phone);
        if (key.Equals(KnownTemplateFields.TargetEmail, StringComparison.OrdinalIgnoreCase))
            return PartyEmail(target);
        if (key.Equals(KnownTemplateFields.TargetNationalId, StringComparison.OrdinalIgnoreCase))
            return PartyNationalId(target);

        return null;
    }

    private static string? PartyDisplayName(Party party)
        => NullIfEmpty(party.Name);

    // E-mail stays on the user: the party's earliest user (loaded by IPartyRepository.GetByIdAsync).
    private static string? PartyEmail(Party party)
        => NullIfEmpty(party.Users.OrderBy(u => u.CreatedAt).FirstOrDefault()?.Email);

    private static string? PartyNationalId(Party party)
        => NullIfEmpty(party.NationalId) ?? NullIfEmpty(party.NationalCode);

    private static void ApplyContractDates(Dictionary<string, string> map, string? startDate, string? endDate)
    {
        var start = ContractDateRules.FormatDisplay(startDate);
        if (!string.IsNullOrWhiteSpace(start))
            map[KnownTemplateFields.StartDate] = start;
        var end = ContractDateRules.FormatDisplay(endDate);
        if (!string.IsNullOrWhiteSpace(end))
            map[KnownTemplateFields.EndDate] = end;
    }

    private static string? NullIfEmpty(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
