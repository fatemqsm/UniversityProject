using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Users.Dtos;
using ContractPlatform.Domain;
using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Users.Commands.UpdateUser;

public sealed class UpdateUserCommandHandler(
    IAppDbContext db,
    ICurrentUser currentUser,
    IUserRepository users,
    IPermissionService permissionService) : IRequestHandler<UpdateUserCommand, BaseResult<AdminUserDto>>
{
    public async Task<BaseResult<AdminUserDto>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var account = await UserAdministration.LoadTenantUserAsync(db, request.UserId, cancellationToken)
            ?? throw new NotFoundException("کاربر یافت نشد.");
        currentUser.EnsureTenantScope(account.Party!.TenantId, PermissionCatalog.SystemUsersManage);
        // Editing your own profile is fine; editing a more privileged user is not.
        if (account.Id != currentUser.UserId)
        {
            var actorCodes = await UserAdministration.ActorPermissionsAsync(permissionService, currentUser, cancellationToken);
            UserAdministration.EnsureNotSuperior(actorCodes, account);
        }

        var username = request.Username.Trim().ToLowerInvariant();
        if (!string.Equals(account.Username, username, StringComparison.Ordinal))
        {
            var existingUsername = await users.GetByUsernameAsync(username, cancellationToken);
            if (existingUsername is not null && existingUsername.Id != account.Id)
                throw new DomainException("user.username.exists", "این نام کاربری قبلاً ثبت شده است.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        if (!string.Equals(account.Email, email, StringComparison.Ordinal))
        {
            var existing = await users.GetByEmailAsync(email, cancellationToken);
            if (existing is not null && existing.Id != account.Id)
                throw new DomainException("user.email.exists", "این ایمیل قبلاً ثبت شده است.");
        }

        account.ChangeDisplayName(request.DisplayName);
        account.ChangeUsername(username);
        account.ChangeEmail(email);
        UserAdministration.Audit(db, currentUser, account.Party.TenantId, AuditAction.UserUpdated, account.Id);

        await db.SaveChangesAsync(cancellationToken);

        return BaseResult.Ok(await AdminUserMapper.Project(
                db.Users.IgnoreQueryFilters().AsNoTracking().Where(x => x.Id == account.Id))
            .FirstAsync(cancellationToken));
    }
}
