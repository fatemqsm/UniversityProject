using ContractPlatform.Application.Abstractions;
using ContractPlatform.Domain;
using ContractPlatform.Domain.Entities;

namespace ContractPlatform.Application.Features.Tenants;

/// <summary>Default party types and contract rules every tenant starts with.</summary>
public static class TenantDefaults
{
    private static readonly (string Code, string Name, int DisplayOrder)[] PartyTypes =
    [
        (PartyTypeCodes.HealthcareCenter, "مرکز درمانی", 1),
        (PartyTypeCodes.InsuranceCompany, "شرکت بیمه", 2),
        (PartyTypeCodes.Bank, "بانک", 3),
        (PartyTypeCodes.OtherOrganization, "سایر", 4),
        (PartyTypeCodes.Pharmacy, "داروخانه", 5),
        (PartyTypeCodes.Clinic, "درمانگاه", 6),
        (PartyTypeCodes.Dentistry, "دندانپزشکی", 7),
        (PartyTypeCodes.Laboratory, "آزمایشگاه", 8),
        (PartyTypeCodes.ImagingCenter, "تصویر برداری", 9),
        (PartyTypeCodes.Hospital, "بیمارستان", 10),
        (PartyTypeCodes.Optometry, "عینک سازی", 11),
        (PartyTypeCodes.Doctor, "مطب", 12),
        (PartyTypeCodes.Physiotherapy, "فیزیوتراپی", 13),
        (PartyTypeCodes.RehabilitationTherapies, "کاردرمانی و گفتار درمانی", 14)
    ];

    // Each of these may contract with an insurance company.
    private static readonly string[] ContractRuleFromCodes =
    [
        PartyTypeCodes.Bank,
        PartyTypeCodes.OtherOrganization,
        PartyTypeCodes.Pharmacy,
        PartyTypeCodes.Clinic,
        PartyTypeCodes.Dentistry,
        PartyTypeCodes.Laboratory,
        PartyTypeCodes.ImagingCenter,
        PartyTypeCodes.Hospital,
        PartyTypeCodes.Optometry,
        PartyTypeCodes.Doctor,
        PartyTypeCodes.Physiotherapy,
        PartyTypeCodes.RehabilitationTherapies
    ];

    /// <summary>Adds the tenant's own copy of the defaults to the context; the caller saves.</summary>
    public static IReadOnlyList<PartyType> Add(IAppDbContext db, Guid tenantId)
    {
        var types = PartyTypes
            .Select(t => PartyType.Create(tenantId, t.Code, t.Name, t.DisplayOrder))
            .ToList();
        foreach (var type in types)
            db.Add(type);

        var insurance = types.Single(t => t.Code == PartyTypeCodes.InsuranceCompany);
        foreach (var fromCode in ContractRuleFromCodes)
            db.Add(PartyTypeContractRule.Create(
                types.Single(t => t.Code == fromCode), insurance, ContractTypes.HealthcareInsurance));

        return types;
    }
}
