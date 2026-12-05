using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.ContractRequests.Queries.SearchAdminContractRequests;

/// <param name="TenantId">شناسهٔ سازمان.</param>
/// <param name="Status">وضعیت رکورد.</param>
/// <param name="Page">شمارهٔ صفحه، از ۱.</param>
/// <param name="PageSize">تعداد موارد هر صفحه.</param>
/// <param name="SortBy">نام فیلد مرتب‌سازی نتایج.</param>
/// <param name="SortDir">جهت مرتب‌سازی، با مقدار asc برای ترتیب صعودی.</param>
/// <param name="Search">عبارت جست‌وجو برای محدود کردن نتایج.</param>
public sealed record SearchAdminContractRequestsQuery(
    Guid? TenantId = null,
    string? Status = null,
    int Page = 1,
    int PageSize = 20,
    string? SortBy = null,
    string? SortDir = null,
    string? Search = null) : IRequest<BaseResult<PagedResult<AdminContractRequestDto>>>;

public sealed class SearchAdminContractRequestsQueryValidator : AbstractValidator<SearchAdminContractRequestsQuery>
{
    public SearchAdminContractRequestsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
