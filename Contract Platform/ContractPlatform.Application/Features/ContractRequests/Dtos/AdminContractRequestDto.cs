using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.ContractRequests.Dtos;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="TenantId">شناسهٔ سازمان.</param>
/// <param name="TenantName">نام سازمان.</param>
/// <param name="TenantCode">کد سازمان.</param>
/// <param name="RequesterPartyId">شناسهٔ طرف درخواست‌کننده.</param>
/// <param name="RequesterName">نام طرف درخواست‌کننده.</param>
/// <param name="TargetPartyId">شناسهٔ طرف مقابل قرارداد.</param>
/// <param name="TargetName">نام طرف مقابل قرارداد.</param>
/// <param name="ContractType">نوع قرارداد.</param>
/// <param name="Status">وضعیت رکورد.</param>
/// <param name="RejectionReason">دلیل رد درخواست.</param>
/// <param name="ResultingContractId">شناسهٔ قرارداد ایجادشده از درخواست.</param>
/// <param name="CreatedAt">زمان ایجاد رکورد.</param>
public sealed record AdminContractRequestDto(
    Guid Id,
    Guid TenantId,
    string TenantName,
    string TenantCode,
    Guid RequesterPartyId,
    string RequesterName,
    Guid TargetPartyId,
    string TargetName,
    string ContractType,
    string Status,
    string? RejectionReason,
    Guid? ResultingContractId,
    DateTime CreatedAt)
{
    /// <summary>عنوان نمایشی وضعیت.</summary>
    public string StatusLabel => AuditText.Label(Status);
}
