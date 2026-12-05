using ContractPlatform.Application.Features.PartyTypes.Dtos;

namespace ContractPlatform.Application.Features.Users.Dtos;

// PermissionsVersion goes back as ExpectedVersion when the permissions are edited.
/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="TenantId">شناسهٔ سازمان.</param>
/// <param name="Username">نام کاربری ورود.</param>
/// <param name="Email">نشانی ایمیل.</param>
/// <param name="DisplayName">نام نمایشی کاربر.</param>
/// <param name="Permissions">فهرست کدهای مجوز کاربر.</param>
/// <param name="PermissionsVersion">شمارهٔ نسخهٔ مجوزهای کاربر.</param>
/// <param name="PartyId">شناسهٔ طرف قرارداد.</param>
/// <param name="PartyName">نام طرف قرارداد.</param>
/// <param name="PartyType">اطلاعات نوع طرف قرارداد.</param>
/// <param name="IsActive">وضعیت فعال بودن رکورد.</param>
/// <param name="Phone">شمارهٔ تماس.</param>
/// <param name="TenantName">نام سازمان.</param>
/// <param name="TenantCode">کد سازمان.</param>
/// <param name="PartyIsActive">وضعیت فعال بودن طرف قرارداد.</param>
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
