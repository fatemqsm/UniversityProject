using ContractPlatform.Application.Features.PartyTypes.Dtos;

namespace ContractPlatform.Application.Features.Users.Dtos;

// PermissionsVersion goes back as ExpectedVersion when the permissions are edited.
public sealed record AdminUserDto(
    Guid Id,
    Guid TenantId,
    string Username,
    string Email,
    string DisplayName,
    IReadOnlyList<string> Permissions,
    int PermissionsVersion,
    Guid PartyId,
    string PartyName,
    PartyTypeDto PartyType,
    bool IsActive,
    string? Phone = null,
    string? TenantName = null,
    string? TenantCode = null,
    bool PartyIsActive = true);
