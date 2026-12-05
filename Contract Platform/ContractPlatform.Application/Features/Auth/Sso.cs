using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes;
using ContractPlatform.Application.Features.Users;
using ContractPlatform.Domain;
using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace ContractPlatform.Application.Features.Auth;

/// <param name="Code">کد ورود یکپارچه برای اعتبارسنجی هویت کاربر.</param>
public sealed record SsoLoginCommand(string Code) : IRequest<BaseResult<SsoLoginResponse>>;

/// <param name="Password">رمز عبور انتخاب‌شده برای تکمیل ثبت حساب.</param>
public sealed record SsoCompleteCommand(string Password) : IRequest<BaseResult<LoginResponse>>;

/// <param name="RequiresPasswordSetup">نیاز به تعیین رمز عبور.</param>
/// <param name="Session">اطلاعات نشست ورود کاربر.</param>
/// <param name="DisplayName">نام نمایشی کاربر.</param>
/// <param name="UserId">شناسهٔ کاربر.</param>
/// <param name="IsNewUser">جدید بودن کاربر در پلتفرم.</param>
public sealed record SsoLoginResponse(
    bool RequiresPasswordSetup,
    LoginResponse? Session,
    string? DisplayName,
    Guid? UserId = null,
    bool IsNewUser = false);

public sealed class SsoLoginValidator : AbstractValidator<SsoLoginCommand>
{
    public SsoLoginValidator()
    {
        RuleFor(x => x.Code).NotEmpty().WithMessage("کد ورود یکپارچه الزامی است.");
    }
}

public sealed class SsoCompleteValidator : AbstractValidator<SsoCompleteCommand>
{
    public SsoCompleteValidator()
    {
        RuleFor(x => x.Password).NotEmpty().WithMessage("رمز عبور الزامی است.");
    }
}

public sealed class SsoLoginHandler(

    ISsoValidationClient sso,
    IUserRepository users,
    IJwtTokenService jwt,
    IPasswordHasher passwordHasher,
    IAppDbContext db) : IRequestHandler<SsoLoginCommand, BaseResult<SsoLoginResponse>>
{
    public async Task<BaseResult<SsoLoginResponse>> Handle(SsoLoginCommand request, CancellationToken cancellationToken)
    {
        var ssoUser = await sso.ValidateCodeAsync(request.Code, cancellationToken);
        SsoUserFactory.EnsureValid(ssoUser);

        var username = SsoUserFactory.Username(ssoUser);
        var existing = await users.GetByUsernameAsync(username, cancellationToken);
        if (existing is not null)
        {
            // Username is the only SSO key. Only a Sepid-tenant user may be signed in this way;
            // never a platform user or another tenant's account with the same username.
            if (existing.IsPlatformUser || existing.Party?.Tenant?.Code != TenantCodes.Sepid)
                throw new DomainException("sso.user.conflict", "این نام کاربری متعلق به حساب دیگری در سامانه است.");
            if (!LoginResponses.CanSignIn(existing))
                throw new DomainException("sso.user.inactive", "حساب کاربری غیرفعال است.");

            return BaseResult.Ok(new SsoLoginResponse(
                false,
                LoginResponses.For(existing, jwt),
                existing.DisplayName,
                existing.Id));
        }

        // Tracked, so the new party's Tenant navigation is set and the token carries tenant_code.
        var tenant = await db.Tenants
            .Where(t => t.IsActive && t.Code == TenantCodes.Sepid)
            .OrderBy(t => t.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new DomainException("sso.tenant.missing", "سازمان فعالی برای ورود یکپارچه یافت نشد.");

        var partyType = await SsoUserFactory.ResolvePartyTypeAsync(db, tenant.Id, ssoUser, cancellationToken)
            ?? throw new DomainException("sso.partytype.missing", "نوع طرف قرارداد مرکز درمانی برای ورود یکپارچه یافت نشد.");

        var nationalCode = SsoUserFactory.NationalCode(ssoUser);
        var nationalId = SsoUserFactory.NationalId(ssoUser);
        // A party already holds this unique identity but the username is new: do not guess which
        // party the user belongs to, and do not create a duplicate.
        if (await SsoUserFactory.PartyIdentityExistsAsync(db, nationalCode, nationalId, cancellationToken))
            throw new DomainException("sso.party.exists", "طرف قراردادی با این شناسه ملی قبلاً ثبت شده است.");

        var party = Party.Create(
            tenant.Id,
            SsoUserFactory.DisplayName(ssoUser),
            partyType.Id,
            SsoUserFactory.MapLegalType(ssoUser.LegalKind),
            string.IsNullOrWhiteSpace(ssoUser.MobileNo) ? null : ssoUser.MobileNo.Trim(),
            nationalCode,
            nationalId,
            SsoUserFactory.SiamCode(ssoUser));
        var user = User.Create(
            party,
            username,
            "",
            SsoUserFactory.TemporaryPasswordHash(passwordHasher),
            SsoUserFactory.PersonName(ssoUser));

        // Self sign-up: a contract party's everyday permissions, granted by nobody.
        var permissions = await UserAdministration.LoadPermissionsAsync(
            db, PermissionBundles.PartyUser.Codes, cancellationToken);
        user.ReplacePermissions(permissions, grantedByUserId: null);
        // The temporary password is replaced once through SsoComplete.
        user.RequirePasswordSetup();

        db.Add(party);
        db.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        var persisted = await users.GetByIdIgnoreFiltersAsync(user.Id, cancellationToken) ?? user;
        return BaseResult.Ok(new SsoLoginResponse(
            true,
            LoginResponses.For(persisted, jwt),
            persisted.DisplayName,
            persisted.Id,
            true));
    }
}

public sealed class SsoCompleteHandler(
    IUserRepository users,
    IAppDbContext db,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwt,
    ICurrentUser currentUser) : IRequestHandler<SsoCompleteCommand, BaseResult<LoginResponse>>
{
    // Only the first password of an SSO sign-up; afterwards a password change needs reauthentication,
    // which this endpoint (a bearer token alone) is not.
    public async Task<BaseResult<LoginResponse>> Handle(SsoCompleteCommand request, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdIgnoreFiltersAsync(currentUser.UserId, cancellationToken)
            ?? throw new NotFoundException("کاربر یافت نشد.");

        user.CompletePasswordSetup(passwordHasher.Hash(request.Password));
        await db.SaveChangesAsync(cancellationToken);
        return BaseResult.Ok(LoginResponses.For(user, jwt));
    }
}

internal static class SsoUserFactory
{
    public static void EnsureValid(SsoUserDto user)
    {
        if (string.IsNullOrWhiteSpace(user.Username))
            throw new DomainException("sso.user.invalid", "اطلاعات کاربر برگشتی از سرویس ورود یکپارچه نامعتبر است.");

        if (string.IsNullOrWhiteSpace(user.NationalCode) && user.OwnerNationalID is not > 0)
            throw new DomainException("sso.user.invalid", "اطلاعات کاربر برگشتی از سرویس ورود یکپارچه نامعتبر است.");
    }

    public static string Username(SsoUserDto user)
    {
        var raw = user.Username!.Trim();
        var local = raw.Contains('@') ? raw[..raw.IndexOf('@')] : raw;
        return local.Trim().ToLowerInvariant();
    }

    // Organization name (Party.Name).
    public static string DisplayName(SsoUserDto user)
    {
        var name = $"{user.MedicalCenterName}".Trim();
        return string.IsNullOrWhiteSpace(name) ? "MedicalCenterName" : name;
    }

    // The person's name (User.DisplayName); falls back to the organization name.
    public static string PersonName(SsoUserDto user)
    {
        var name = $"{user.FirstName} {user.LastName}".Trim();
        return string.IsNullOrWhiteSpace(name) ? DisplayName(user) : name;
    }

    // Sign-up runs before login, so this checks every tenant (the indexes are global).
    public static Task<bool> PartyIdentityExistsAsync(
        IAppDbContext db,
        string? nationalCode,
        string? nationalId,
        CancellationToken cancellationToken)
    {
        if (nationalCode is null && nationalId is null)
            return Task.FromResult(false);

        return db.Parties.IgnoreQueryFilters().AnyAsync(
            p => (nationalCode != null && p.NationalCode == nationalCode)
                 || (nationalId != null && p.NationalId == nationalId),
            cancellationToken);
    }

    public static string? NationalCode(SsoUserDto user)
        => user.NationalCode?.Length == 11 ? user.NationalCode : null;

    public static string? NationalId(SsoUserDto user)
        => user.NationalCode?.Length == 10 ? user.NationalCode : null;

    public static string? SiamCode(SsoUserDto user)
    {
        if (!string.IsNullOrWhiteSpace(user.SiamCode))
            return user.SiamCode.Trim();
        return user.UserId > 0 ? user.UserId.ToString() : null;
    }

    public static string TemporaryPasswordHash(IPasswordHasher passwordHasher)
        => passwordHasher.Hash(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));

    public static async Task<PartyType?> ResolvePartyTypeAsync(
        IAppDbContext db,
        Guid tenantId,
        SsoUserDto ssoUser,
        CancellationToken cancellationToken)
    {
        var code = MapPartyTypeCode(ssoUser);
        if (!string.IsNullOrWhiteSpace(code))
        {
            // Sign-up runs before login, so the tenant comes from the caller, not the query filter.
            var byCode = await PartyTypeResolver.OfTenant(db, tenantId).AsNoTracking()
                .Where(x => x.IsActive && x.Code == code)
                .OrderBy(x => x.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);
            if (byCode is not null)
                return byCode;
        }
        return null;
    }

    public static LegalType MapLegalType(string? legalKind)
        => ParseLegalKind(legalKind) == SepidLegalKind.Legal ? Domain.Enums.LegalType.LegalEntity : Domain.Enums.LegalType.Individual;

    private static string? MapPartyTypeCode(SsoUserDto user)
    {
        if (!TryParseMedicalCenterKind(user, out var kind))
            return MedicalCenterKindValue(user)?.Trim().ToUpperInvariant();

        return kind switch
        {
            SepidMedicalCenterKind.Pharmacy => PartyTypeCodes.Pharmacy,
            SepidMedicalCenterKind.Clinic => PartyTypeCodes.Clinic,
            SepidMedicalCenterKind.Dentistry => PartyTypeCodes.Dentistry,
            SepidMedicalCenterKind.Laboratory => PartyTypeCodes.Laboratory,
            SepidMedicalCenterKind.ImagingCenter => PartyTypeCodes.ImagingCenter,
            SepidMedicalCenterKind.Hospital => PartyTypeCodes.Hospital,
            SepidMedicalCenterKind.Optometry => PartyTypeCodes.Optometry,
            SepidMedicalCenterKind.Doctor => PartyTypeCodes.Doctor,
            SepidMedicalCenterKind.Physiotherapy => PartyTypeCodes.Physiotherapy,
            SepidMedicalCenterKind.RehabilitationTherapies => PartyTypeCodes.RehabilitationTherapies,
            _ => null
        };
    }

    private static bool TryParseMedicalCenterKind(SsoUserDto user, out SepidMedicalCenterKind kind)
    {
        var raw = MedicalCenterKindValue(user);
        if (!string.IsNullOrWhiteSpace(raw) && Enum.TryParse(raw, true, out kind))
            return true;
        if (int.TryParse(raw, out var number) && Enum.IsDefined(typeof(SepidMedicalCenterKind), number))
        {
            kind = (SepidMedicalCenterKind)number;
            return true;
        }

        kind = default;
        return false;
    }

    private static string? MedicalCenterKindValue(SsoUserDto user)
    {
        if (!string.IsNullOrWhiteSpace(user.MedicalCenterKind))
            return user.MedicalCenterKind.Trim();
        return user.MedicalCenterKinds?.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))?.Trim();
    }

    private static SepidLegalKind? ParseLegalKind(string? value)
        => Enum.TryParse<SepidLegalKind>(value, true, out var parsed) ? parsed : null;
}
