using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Users.Dtos;
using ContractPlatform.Domain;
using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Users.Commands.UpdateUserPermissions;

public sealed class UpdateUserPermissionsCommandHandler(
    IAppDbContext db,
    ICurrentUser currentUser,
    IPermissionService permissionService) : IRequestHandler<UpdateUserPermissionsCommand, BaseResult<AdminUserDto>>
{
    public async Task<BaseResult<AdminUserDto>> Handle(UpdateUserPermissionsCommand request, CancellationToken cancellationToken)
    {
        var account = await UserAdministration.LoadTenantUserAsync(db, request.UserId, cancellationToken)
            ?? throw new NotFoundException("کاربر یافت نشد.");
        currentUser.EnsureTenantScope(account.Party!.TenantId, PermissionCatalog.SystemUsersManage);
        UserAdministration.EnsureNotSelf(currentUser, account);
        if (account.PermissionsVersion != request.ExpectedVersion)
            throw StaleVersion();

        var actorCodes = await UserAdministration.ActorPermissionsAsync(permissionService, currentUser, cancellationToken);
        var before = account.Permissions.Select(p => p.Permission.Code).ToList();
        var after = UserAdministration.ResolveGrant(actorCodes, before, request.Permissions);
        var permissions = await UserAdministration.LoadPermissionsAsync(db, after, cancellationToken);
        account.ReplacePermissions(permissions, currentUser.UserId);

        var added = after.Except(before, StringComparer.OrdinalIgnoreCase).ToList();
        var removed = before.Except(after, StringComparer.OrdinalIgnoreCase).ToList();
        if (added.Count > 0 || removed.Count > 0)
            UserAdministration.Audit(
                db, currentUser, account.Party.TenantId, AuditAction.UserPermissionsChanged, account.Id,
                new { Added = added, Removed = removed });

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw StaleVersion();
        }

        await permissionService.InvalidateAsync([account.Id], cancellationToken);
        return BaseResult.Ok(await AdminUserMapper.Project(
                db.Users.IgnoreQueryFilters().AsNoTracking().Where(x => x.Id == account.Id))
            .FirstAsync(cancellationToken));
    }

    private static DomainException StaleVersion()
        => new("user.permissions.stale", "دسترسی‌های این کاربر هم‌زمان تغییر کرده است. صفحه را تازه کنید و دوباره تلاش کنید.");
}
