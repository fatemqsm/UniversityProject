using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using ContractPlatform.Application.Features.Users;
using ContractPlatform.Domain;
using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Parties;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="Name">نام رکورد.</param>
/// <param name="PartyType">اطلاعات نوع طرف قرارداد.</param>
/// <param name="NationalId">شناسه یا کد ملی طرف قرارداد.</param>
/// <param name="Email">نشانی ایمیل.</param>
/// <param name="Phone">شمارهٔ تماس.</param>
/// <param name="IsActive">وضعیت فعال بودن رکورد.</param>
/// <param name="HasBaleWallet">وضعیت ثبت کیف پول بله.</param>
public sealed record PartyDto(
    Guid Id,
    string Name,
    PartyTypeDto PartyType,
    string? NationalId = "",
    string? Email = "",
    string? Phone = "",
    bool? IsActive = true,
    bool HasBaleWallet = false);

public sealed record CreatePartyCommand(
    string Name,
    int PartyTypeId,
    string Username,
    string Email,
    string Password,
    string? NationalId,
    string? Phone,
    string? BaleBotToken,
    string? BaleWalletId,
    // The first user's complete permission set; the creator must be allowed to grant each one.
    IReadOnlyList<string> Permissions,
    // Set from the admin route only (System.Parties.Manage); a tenant user creates in its own tenant.
    Guid? TenantId = null) : IRequest<BaseResult<PartyDto>>;

public sealed class CreatePartyValidator : AbstractValidator<CreatePartyCommand>
{
    public CreatePartyValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PartyTypeId).GreaterThan(0);
        RuleFor(x => x.Username).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(100);
        RuleFor(x => x.Permissions).PermissionCodeList();
        RuleFor(x => x.TenantId).NotEqual(Guid.Empty).When(x => x.TenantId is not null);
        RuleFor(x => x.BaleBotToken)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.BaleBotToken));
        RuleFor(x => x.BaleWalletId)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.BaleWalletId));
    }
}

public sealed class CreatePartyHandler(
    IAppDbContext db,
    ICurrentUser user,
    IUserRepository users,
    IPasswordHasher passwordHasher,
    IPermissionService permissionService)
    : IRequestHandler<CreatePartyCommand, BaseResult<PartyDto>>
{
    public async Task<BaseResult<PartyDto>> Handle(CreatePartyCommand request, CancellationToken cancellationToken)
    {
        var tenantId = request.TenantId ?? user.TenantId;
        user.EnsureTenantScope(tenantId, PermissionCatalog.SystemPartiesManage);
        if (!await db.Tenants.AsNoTracking().AnyAsync(t => t.Id == tenantId && t.IsActive, cancellationToken))
            throw new NotFoundException("Tenant فعال یافت نشد.");

        var username = request.Username.Trim().ToLowerInvariant();
        if (await users.GetByUsernameAsync(username, cancellationToken) is not null)
            throw new DomainException("party.username.exists", "این نام کاربری قبلاً ثبت شده است.");

        var email = request.Email.Trim().ToLowerInvariant();
        if (await users.GetByEmailAsync(email, cancellationToken) is not null)
            throw new DomainException("party.email.exists", "این ایمیل قبلاً ثبت شده است.");

        // Checked before anything is created: the whole operation fails on one ungrantable code.
        var actorCodes = await UserAdministration.ActorPermissionsAsync(permissionService, user, cancellationToken);
        var codes = UserAdministration.ResolveGrant(actorCodes, [], request.Permissions);
        var permissions = await UserAdministration.LoadPermissionsAsync(db, codes, cancellationToken);

        var partyType = await PartyTypeResolver.GetActiveAsync(db, tenantId, request.PartyTypeId, cancellationToken);
        var party = Party.Create(
            tenantId,
            request.Name,
            partyType.Id,
            LegalType.LegalEntity,
            request.Phone,
            nationalId: request.NationalId);
        // First user of the new party; the form has one name, used for both.
        var account = User.Create(
            party,
            username,
            email,
            passwordHasher.Hash(request.Password),
            request.Name.Trim());
        account.ReplacePermissions(permissions, user.UserId);
        if (!string.IsNullOrWhiteSpace(request.BaleBotToken) || !string.IsNullOrWhiteSpace(request.BaleWalletId))
        {
            var canReceive = await PartyContractRole.CanReceiveContractsAsync(db, partyType.Id, cancellationToken);
            if (!canReceive)
                throw new DomainException(
                    "party.bale.target.only",
                    "توکن بازو و کیف‌پول بله فقط برای طرف قرارداد قابل ثبت است.");
            party.EnsureBaleCredentials(request.BaleBotToken, request.BaleWalletId);
        }
        // Party, first user, grants and both audit rows (in the party's tenant) are saved together.
        db.Add(party);
        db.Add(account);
        db.Add(AuditLog.Create(
            tenantId, user.UserId, AuditAction.PartyCreated, AuditEntityType.Party, party.Id, ipAddress: user.IpAddress));
        UserAdministration.Audit(
            db, user, tenantId, AuditAction.UserCreated, account.Id, new { Permissions = codes });
        await db.SaveChangesAsync(cancellationToken);
        return BaseResult.Ok(new PartyDto(
            party.Id,
            party.Name,
            PartyTypeDto.From(partyType),
            party.NationalId,
            account.Email,
            party.Phone,
            party.IsActive,
            party.HasBaleWallet));
    }
}
