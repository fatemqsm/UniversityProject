using ContractPlatform.Domain.Common;

namespace ContractPlatform.Domain.Entities;

public sealed class PartyType : Entity<int>
{
    public Guid TenantId { get; private set; }
    public Tenant Tenant { get; private set; } = null!;
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }
    public int DisplayOrder { get; private set; }

    private PartyType() { }

    public static PartyType Create(
        Guid tenantId,
        string code,
        string name,
        int displayOrder,
        string? description = null)
    {
        if (tenantId == Guid.Empty)
            throw new DomainException("partytype.tenant.required", "Tenant نوع طرف قرارداد الزامی است.");
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("partytype.code.required", "کد نوع طرف قرارداد الزامی است.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("partytype.name.required", "نام نوع طرف قرارداد الزامی است.");

        return new PartyType
        {
            TenantId = tenantId,
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            IsActive = true,
            DisplayOrder = displayOrder,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("partytype.name.required", "نام نوع طرف قرارداد الزامی است.");

        var trimmed = name.Trim();
        if (Name == trimmed)
            return;

        Name = trimmed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetDescription(string? description)
    {
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetDisplayOrder(int displayOrder)
    {
        if (displayOrder <= 0)
            throw new DomainException("partytype.displayorder.invalid", "ترتیب نمایش باید بزرگ‌تر از صفر باشد.");
        if (DisplayOrder == displayOrder)
            return;

        DisplayOrder = displayOrder;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        if (IsActive)
            return;

        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        if (!IsActive)
            return;

        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void EnsureActive()
    {
        if (!IsActive)
            throw new DomainException("partytype.inactive", "این نوع طرف قرارداد فعال نیست.");
    }
}
