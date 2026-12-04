using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes;
using ContractPlatform.Application.Features.Users.Dtos;
using ContractPlatform.Domain;
using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Users.Commands.CreateUser;

public sealed class CreateUserCommandHandler(
    IAppDbContext db,
    ICurrentUser currentUser,
    IUserRepository users,
    IPasswordHasher passwordHasher,
    IPermissionService permissionService) : IRequestHandler<CreateUserCommand, BaseResult<AdminUserDto>>
{
    public async Task<BaseResult<AdminUserDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        currentUser.EnsureTenantScope(request.TenantId, PermissionCatalog.SystemUsersManage);

        var tenant = await db.Tenants.AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.TenantId, cancellationToken)
            ?? throw new NotFoundException("Tenant یافت نشد.");
        if (!tenant.IsActive)
            throw new DomainException("tenant.inactive", "این Tenant فعال نیست.");

        var username = request.Username.Trim().ToLowerInvariant();
        if (await users.GetByUsernameAsync(username, cancellationToken) is not null)
            throw new DomainException("user.username.exists", "این نام کاربری قبلاً ثبت شده است.");

        var email = request.Email.Trim().ToLowerInvariant();
        if (await users.GetByEmailAsync(email, cancellationToken) is not null)
            throw new DomainException("user.email.exists", "این ایمیل قبلاً ثبت شده است.");

        // Checked before anything is created: the whole operation fails on one ungrantable code.
        var actorCodes = await UserAdministration.ActorPermissionsAsync(permissionService, currentUser, cancellationToken);
        var codes = UserAdministration.ResolveGrant(actorCodes, [], request.Permissions);
        var permissions = await UserAdministration.LoadPermissionsAsync(db, codes, cancellationToken);

        var party = request.PartyId is Guid partyId
            ? await LoadExistingPartyAsync(tenant.Id, partyId, cancellationToken)
            : await NewPartyAsync(tenant.Id, request, cancellationToken);

        var account = User.Create(
            party,
            username,
            email,
            passwordHasher.Hash(request.Password),
            request.DisplayName);
        account.ReplacePermissions(permissions, currentUser.UserId);

        // The party (if new), the user, its grants and the audit row are saved together.
        if (request.PartyId is null)
            db.Add(party);
        db.Add(account);
        UserAdministration.Audit(
            db, currentUser, tenant.Id, AuditAction.UserCreated, account.Id, new { Permissions = codes });
        await db.SaveChangesAsync(cancellationToken);

        return BaseResult.Ok(await AdminUserMapper.Project(
                db.Users.IgnoreQueryFilters().AsNoTracking().Where(x => x.Id == account.Id))
            .FirstAsync(cancellationToken));
    }

    // Same tenant only: the user's tenant comes from the party.
    private async Task<Party> LoadExistingPartyAsync(Guid tenantId, Guid partyId, CancellationToken cancellationToken)
        => await db.Parties.IgnoreQueryFilters()
               .FirstOrDefaultAsync(x => x.Id == partyId && x.TenantId == tenantId, cancellationToken)
           ?? throw new NotFoundException("طرف قرارداد در این Tenant یافت نشد.");

    private async Task<Party> NewPartyAsync(Guid tenantId, CreateUserCommand request, CancellationToken cancellationToken)
    {
        var partyType = await PartyTypeResolver.GetActiveAsync(
            db, tenantId, request.PartyTypeId!.Value, cancellationToken);
        return Party.Create(
            tenantId,
            request.PartyName!,
            partyType.Id,
            LegalType.LegalEntity,
            request.Phone,
            nationalId: request.NationalId);
    }
}
