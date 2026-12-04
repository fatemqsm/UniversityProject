using ContractPlatform.Application.Common;
using MediatR;

namespace ContractPlatform.Application.Features.Parties.Queries.LookupTenantParties;

// Parties of one tenant, for the user-creation picker.
public sealed record LookupTenantPartiesQuery(
    Guid TenantId,
    string? Search = null,
    int? Take = null) : IRequest<BaseResult<LookupResult<TenantPartyLookupDto>>>;

public sealed record TenantPartyLookupDto(
    Guid Id,
    string Name,
    string PartyTypeCode,
    string PartyTypeName);
