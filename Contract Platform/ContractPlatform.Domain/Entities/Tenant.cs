using ContractPlatform.Domain.Common;

namespace ContractPlatform.Domain.Entities;

public sealed class Tenant : Entity
{
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    private Tenant() { }

    public static Tenant Create(string name, string code)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("tenant.name.required", "نام Tenant الزامی است.");
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("tenant.code.required", "کد Tenant الزامی است.");

        return new Tenant
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Code = code.Trim().ToUpperInvariant(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("tenant.name.required", "نام Tenant الزامی است.");

        var trimmed = name.Trim();
        if (Name == trimmed)
            return;

        Name = trimmed;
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
}
