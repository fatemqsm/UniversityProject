using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Contracts.Dtos;

// Platform-admin views of contracts across tenants (System.Contracts.View); read-only.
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
    public string StatusLabel => AuditText.Label(Status);
}

public sealed record AdminContractSignatureDto(string PartyName, string Status, DateTime? SignedAt)
{
    public string StatusLabel => AuditText.Label(Status);
}

public sealed record AdminContractDetailDto(
    AdminContractDto Contract,
    int CurrentVersionNumber,
    string Body,
    IReadOnlyList<AdminContractSignatureDto> Signatures);
