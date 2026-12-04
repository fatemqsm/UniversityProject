using ContractPlatform.Domain.Common;

namespace ContractPlatform.Domain.Entities;

// Junction row: surrogate Id; (TemplateId, PartyTypeId) stays unique.
public sealed class ContractTemplatePartyType : Entity
{
    public Guid TemplateId { get; private set; }
    public ContractTemplate Template { get; private set; } = null!;
    public int PartyTypeId { get; private set; }
    public PartyType PartyType { get; private set; } = null!;

    private ContractTemplatePartyType() { }

    internal static ContractTemplatePartyType Create(Guid templateId, int partyTypeId)
        => new()
        {
            Id = Guid.NewGuid(),
            TemplateId = templateId,
            PartyTypeId = partyTypeId,
            CreatedAt = DateTime.UtcNow
        };
}
