using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.PartyTypes.Queries.LookupPartyTypeCatalog;

/// <param name="TenantId">شناسهٔ سازمان.</param>
/// <param name="Search">عبارت جست‌وجو برای محدود کردن نتایج.</param>
/// <param name="IsActive">وضعیت فعال بودن رکورد.</param>
/// <param name="Take">حداکثر تعداد نتایج درخواستی.</param>
public sealed record LookupPartyTypeCatalogQuery(
    Guid TenantId,
    string? Search = null,
    bool? IsActive = null,
    int? Take = null) : IRequest<BaseResult<LookupResult<PartyTypeLookupDto>>>;
