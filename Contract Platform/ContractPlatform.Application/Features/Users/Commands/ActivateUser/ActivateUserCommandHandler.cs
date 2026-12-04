using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Users.Dtos;
using ContractPlatform.Domain;
using ContractPlatform.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Users.Commands.ActivateUser;

public sealed class ActivateUserCommandHandler(
    IAppDbContext db,
    ICurrentUser currentUser,
    IPermissionService permissionService) : IRequestHandler<ActivateUserCommand, BaseResult<AdminUserDto>>
{
    public async Task<BaseResult<AdminUserDto>> Handle(ActivateUserCommand request, CancellationToken cancellationToken)
    {
        var account = await UserAdministration.LoadTenantUserAsync(db, request.UserId, cancellationToken)
            ?? throw new NotFoundException("کاربر یافت نشد.");
        currentUser.EnsureTenantScope(account.Party!.TenantId, PermissionCatalog.SystemUsersManage);
        UserAdministration.EnsureNotSelf(currentUser, account);
        var actorCodes = await UserAdministration.ActorPermissionsAsync(permissionService, currentUser, cancellationToken);
        UserAdministration.EnsureNotSuperior(actorCodes, account);

        // The party's own state is separate.
        if (!account.IsActive)
        {
            account.Activate();
            UserAdministration.Audit(
                db, currentUser, account.Party.TenantId, AuditAction.UserStatusChanged, account.Id, new { IsActive = true });
            await db.SaveChangesAsync(cancellationToken);
            await permissionService.InvalidateAsync([account.Id], cancellationToken);
        }

        return BaseResult.Ok(await AdminUserMapper.Project(
                db.Users.IgnoreQueryFilters().AsNoTracking().Where(x => x.Id == account.Id))
            .FirstAsync(cancellationToken));
    }
}
