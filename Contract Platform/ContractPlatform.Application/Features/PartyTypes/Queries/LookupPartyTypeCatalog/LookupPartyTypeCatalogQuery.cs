using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.PartyTypes.Queries.LookupPartyTypeCatalog;

public sealed record LookupPartyTypeCatalogQuery(
    Guid TenantId,
    string? Search = null,
    bool? IsActive = null,
    int? Take = null) : IRequest<BaseResult<LookupResult<PartyTypeLookupDto>>>;
