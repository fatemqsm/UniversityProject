using ContractPlatform.Domain.Common;

namespace ContractPlatform.Domain.Entities;

public sealed class ContractVersion : Entity
{
    public Guid ContractId { get; private set; }
    public Contract Contract { get; private set; } = null!;
    public int VersionNumber { get; private set; }
    public string Body { get; private set; } = string.Empty;
    // The author's party is CreatedByUser.Party; a user only acts for its own party.
    public Guid CreatedByUserId { get; private set; }
    public User CreatedByUser { get; private set; } = null!;
    public string? ChangeSummary { get; private set; }
    public bool IsFinal { get; private set; }

    private ContractVersion() { }

    public static ContractVersion Create(
        Guid contractId,
        int versionNumber,
        string body,
        Guid createdByUserId,
        string? changeSummary)
    {
        if (string.IsNullOrWhiteSpace(body))
            throw new DomainException("version.body.required", "متن نسخه قرارداد الزامی است.");
        if (createdByUserId == Guid.Empty)
            throw new DomainException("version.author.required", "کاربر ایجادکننده نسخه الزامی است.");

        return new ContractVersion
        {
            Id = Guid.NewGuid(),
            ContractId = contractId,
            VersionNumber = versionNumber,
            Body = body,
            CreatedByUserId = createdByUserId,
            ChangeSummary = changeSummary,
            IsFinal = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void MarkFinal()
    {
        IsFinal = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
