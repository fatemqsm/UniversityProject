using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Tenants.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.Tenants.Queries.LookupTenants;

/// <param name="Search">عبارت جست‌وجو برای محدود کردن نتایج.</param>
/// <param name="IsActive">وضعیت فعال بودن رکورد.</param>
/// <param name="Take">حداکثر تعداد نتایج درخواستی.</param>
public sealed record LookupTenantsQuery(
    string? Search = null,
    bool? IsActive = null,
    int? Take = null) : IRequest<BaseResult<LookupResult<TenantDto>>>;
