namespace ContractPlatform.Application.Abstractions;

public interface ICurrentUser
{
    Guid UserId { get; }
    // Guid.Empty for a platform user (no party, no tenant).
    Guid TenantId { get; }
    Guid? PartyId { get; }
    IReadOnlyList<Guid> PartyIds { get; }
    string? PartyTypeCode { get; }
    string? Email { get; }
    string? IpAddress { get; }
    bool IsAuthenticated { get; }

    // Effective permissions, loaded from the database per request (CurrentUserMiddleware).
    IReadOnlyCollection<string> Permissions { get; }
    bool Has(string permissionCode);
}

public interface ICurrentUserSetter
{
    void Set(
        Guid userId,
        Guid tenantId,
        IReadOnlyList<Guid> partyIds,
        string? email,
        string? ipAddress,
        string? partyTypeCode);

    void SetPermissions(IReadOnlyCollection<string> permissionCodes);
}
