using ContractPlatform.Domain.Common;

namespace ContractPlatform.Domain.Entities;

// Junction row: surrogate Id; (UserId, PermissionId) stays unique.
public sealed class UserPermission : Entity
{
    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;
    public int PermissionId { get; private set; }
    public Permission Permission { get; private set; } = null!;

    // Who granted it (CreatedAt is when); null for seeded and migrated rows.
    public Guid? GrantedByUserId { get; private set; }

    private UserPermission() { }

    internal static UserPermission Assign(Guid userId, Permission permission, Guid? grantedByUserId)
        => new()
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            PermissionId = permission.Id,
            Permission = permission,
            GrantedByUserId = grantedByUserId,
            CreatedAt = DateTime.UtcNow
        };
}
