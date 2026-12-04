using ContractPlatform.Application.Features.PartyTypes.Dtos;
using ContractPlatform.Application.Features.Users.Dtos;
using ContractPlatform.Domain.Entities;

namespace ContractPlatform.Application.Features.Users;

internal static class AdminUserMapper
{
    // Tenant users only (Party required).
    public static IQueryable<AdminUserDto> Project(IQueryable<User> users)
        => users.Select(user => new AdminUserDto(
            user.Id,
            user.Party!.TenantId,
            user.Username,
            user.Email,
            user.DisplayName,
            user.Permissions.Select(p => p.Permission.Code).OrderBy(c => c).ToList(),
            user.PermissionsVersion,
            user.Party.Id,
            user.Party.Name,
            new PartyTypeDto(
                user.Party.PartyType.Id,
                user.Party.PartyType.Code,
                user.Party.PartyType.Name),
            user.IsActive,
            user.Party.Phone,
            user.Party.Tenant.Name,
            user.Party.Tenant.Code,
            user.Party.IsActive));
}
