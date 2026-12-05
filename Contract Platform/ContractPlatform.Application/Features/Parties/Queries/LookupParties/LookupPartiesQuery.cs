using ContractPlatform.Application.Common;
using MediatR;

namespace ContractPlatform.Application.Features.Parties.Queries.LookupParties;

/// <param name="Search">عبارت جست‌وجو برای محدود کردن نتایج.</param>
/// <param name="Skip">تعداد مواردی که از ابتدای نتیجه رد می‌شوند.</param>
/// <param name="Take">حداکثر تعداد نتایج درخواستی.</param>
public sealed record LookupPartiesQuery(
    string? Search = null,
    int? Skip = null,
    int? Take = null) : IRequest<BaseResult<LookupResult<LookupPartiesQueryResult>>>;




/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="Name">نام رکورد.</param>
public sealed record LookupPartiesQueryResult(
    Guid Id,
    string Name);