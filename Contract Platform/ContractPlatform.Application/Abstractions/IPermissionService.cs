namespace ContractPlatform.Application.Abstractions;

// A user's effective access, read from the database (optionally through the Redis cache).
// IsActive is false when the user, its party or its tenant is inactive, or the user does not exist.
public sealed record PermissionSnapshot(
    Guid UserId,
    bool IsActive,
    Guid? TenantId,
    Guid? PartyId,
    int PermissionsVersion,
    IReadOnlyList<string> Codes)
{
    public bool Has(string code)
        => IsActive && Codes.Contains(code, StringComparer.OrdinalIgnoreCase);
}

public interface IPermissionService
{
    // Cached in Redis; the database on a miss or a Redis outage. Used once per request by CurrentUserMiddleware.
    Task<PermissionSnapshot> GetCachedAsync(Guid userId, CancellationToken cancellationToken);

    // Database only. Use for delegation and other security-sensitive decisions.
    Task<PermissionSnapshot> GetAuthoritativeAsync(Guid userId, CancellationToken cancellationToken);

    // Call after the change is committed; the next request reloads from the database.
    Task InvalidateAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken);
}
