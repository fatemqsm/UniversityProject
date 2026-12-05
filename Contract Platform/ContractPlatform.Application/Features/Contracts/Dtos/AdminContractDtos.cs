using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Contracts.Dtos;

// Platform-admin views of contracts across tenants (System.Contracts.View); read-only.
/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="TenantId">شناسهٔ سازمان.</param>
/// <param name="TenantName">نام سازمان.</param>
/// <param name="TenantCode">کد سازمان.</param>
/// <param name="ContractNumber">شمارهٔ قرارداد.</param>
/// <param name="ContractType">نوع قرارداد.</param>
/// <param name="Status">وضعیت رکورد.</param>
/// <param name="RequesterName">نام طرف درخواست‌کننده.</param>
/// <param name="TargetName">نام طرف مقابل قرارداد.</param>
/// <param name="EffectiveFrom">تاریخ شروع اعتبار قرارداد.</param>
/// <param name="EffectiveTo">تاریخ پایان اعتبار قرارداد.</param>
/// <param name="CreatedAt">زمان ایجاد رکورد.</param>
public sealed record AdminContractDto(
    Guid Id,
    Guid TenantId,
    string TenantName,
    string TenantCode,
    string ContractNumber,
    string ContractType,
    string Status,
    string RequesterName,
    string TargetName,
    string? EffectiveFrom,
    string? EffectiveTo,
    DateTime CreatedAt)
{
    /// <summary>عنوان نمایشی وضعیت.</summary>
    public string StatusLabel => AuditText.Label(Status);
}

/// <param name="PartyName">نام طرف قرارداد.</param>
/// <param name="Status">وضعیت رکورد.</param>
/// <param name="SignedAt">زمان ثبت امضا.</param>
public sealed record AdminContractSignatureDto(string PartyName, string Status, DateTime? SignedAt)
{
    /// <summary>عنوان نمایشی وضعیت.</summary>
    public string StatusLabel => AuditText.Label(Status);
}

/// <param name="Contract">اطلاعات قرارداد.</param>
/// <param name="CurrentVersionNumber">شمارهٔ نسخهٔ فعلی.</param>
/// <param name="Body">متن محتوا.</param>
/// <param name="Signatures">فهرست اطلاعات امضاها.</param>
public sealed record AdminContractDetailDto(
    AdminContractDto Contract,
    int CurrentVersionNumber,
    string Body,
    IReadOnlyList<AdminContractSignatureDto> Signatures);
