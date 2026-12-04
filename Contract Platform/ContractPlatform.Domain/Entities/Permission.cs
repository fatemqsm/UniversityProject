using ContractPlatform.Domain.Common;

namespace ContractPlatform.Domain.Entities;

public sealed class Permission : Entity<int>
{
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;

    private Permission() { }

    public static Permission Create(string code, string name)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("permission.code.required", "کد دسترسی الزامی است.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("permission.name.required", "نام دسترسی الزامی است.");

        // Stored as given: catalog codes are mixed case ("Users.Create"); comparisons ignore case.
        return new Permission
        {
            Code = code.Trim(),
            Name = name.Trim(),
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("permission.name.required", "نام دسترسی الزامی است.");

        var trimmed = name.Trim();
        if (Name == trimmed)
            return;

        Name = trimmed;
        UpdatedAt = DateTime.UtcNow;
    }
}
