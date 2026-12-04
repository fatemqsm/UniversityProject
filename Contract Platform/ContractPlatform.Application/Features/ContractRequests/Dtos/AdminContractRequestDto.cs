using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.ContractRequests.Dtos;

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
    public string StatusLabel => AuditText.Label(Status);
}
