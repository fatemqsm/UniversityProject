using ContractPlatform.Domain;
using ContractPlatform.Domain.Common;

namespace ContractPlatform.Domain.Entities;

public sealed class PartyTypeContractRule : Entity<int>
{
    public Guid TenantId { get; private set; }
    public Tenant Tenant { get; private set; } = null!;
    public int FromPartyTypeId { get; private set; }
    public PartyType FromPartyType { get; private set; } = null!;
    public int ToPartyTypeId { get; private set; }
    public PartyType ToPartyType { get; private set; } = null!;
    // The one contract type allowed between these party types; requests take it from their rule.
    public string ContractType { get; private set; } = string.Empty;

    private PartyTypeContractRule() { }

    // Pass tracked or newly added party types: EF fixes up the ids of new ones on save.
    public static PartyTypeContractRule Create(PartyType from, PartyType to, string contractType)
    {
        if (string.IsNullOrWhiteSpace(contractType))
            throw new DomainException("partytypecontractrule.contracttype.required", "نوع قرارداد الزامی است.");
        if (from is null)
            throw new DomainException("partytypecontractrule.from.required", "نوع مبدأ الزامی است.");
        if (to is null)
            throw new DomainException("partytypecontractrule.to.required", "نوع مقصد الزامی است.");
        if (ReferenceEquals(from, to))
            throw new DomainException("partytypecontractrule.same", "نوع مبدأ و مقصد نمی‌توانند یکسان باشند.");
        if (from.TenantId == Guid.Empty || from.TenantId != to.TenantId)
            throw new DomainException("partytypecontractrule.tenant.mismatch", "نوع مبدأ و مقصد باید متعلق به یک Tenant باشند.");

        return new PartyTypeContractRule
        {
            TenantId = from.TenantId,
            FromPartyType = from,
            FromPartyTypeId = from.Id,
            ToPartyType = to,
            ToPartyTypeId = to.Id,
            ContractType = ContractTypes.Canonical(contractType),
            CreatedAt = DateTime.UtcNow
        };
    }
}
