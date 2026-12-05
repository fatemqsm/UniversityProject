using ContractPlatform.Application.Common;
using MediatR;

namespace ContractPlatform.Application.Features.Parties.Queries.LookupTenantParties;

// Parties of one tenant, for the user-creation picker.
/// <param name="TenantId">شناسهٔ سازمان.</param>
/// <param name="Search">عبارت جست‌وجو برای محدود کردن نتایج.</param>
/// <param name="Take">حداکثر تعداد نتایج درخواستی.</param>
public sealed record LookupTenantPartiesQuery(
    Guid TenantId,
    string? Search = null,
    int? Take = null) : IRequest<BaseResult<LookupResult<TenantPartyLookupDto>>>;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="Name">نام رکورد.</param>
/// <param name="PartyTypeCode">کد نوع طرف قرارداد.</param>
/// <param name="PartyTypeName">نام نوع طرف قرارداد.</param>
public sealed record TenantPartyLookupDto(
    Guid Id,
    string Name,
    string PartyTypeCode,
    string PartyTypeName);
