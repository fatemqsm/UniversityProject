using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Tenants.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.Tenants.Queries.LookupTenants;

public sealed record LookupTenantsQuery(
    string? Search = null,
    bool? IsActive = null,
    int? Take = null) : IRequest<BaseResult<LookupResult<TenantDto>>>;
