using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.ContractRequests.Queries.SearchContractRequests;

/// <param name="Page">شمارهٔ صفحه، از ۱.</param>
/// <param name="PageSize">تعداد موارد هر صفحه.</param>
/// <param name="SortBy">نام فیلد مرتب‌سازی نتایج.</param>
/// <param name="SortDir">جهت مرتب‌سازی، با مقدار asc برای ترتیب صعودی.</param>
/// <param name="Search">عبارت جست‌وجو برای محدود کردن نتایج.</param>
/// <param name="Status">وضعیت رکورد.</param>
/// <param name="Queue">صف مورد استفاده برای فیلتر درخواست‌ها.</param>
public sealed record SearchContractRequestsQuery(
    int Page = 1,
    int PageSize = 20,
    string? SortBy = null,
    string? SortDir = null,
    string? Search = null,
    string? Status = null,
    string? Queue = null) : IRequest<BaseResult<PagedResult<ContractRequestDto>>>;

public sealed class SearchContractRequestsQueryValidator : AbstractValidator<SearchContractRequestsQuery>
{
    public SearchContractRequestsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.SortDir)
            .Must(d => d is null
                || d.Equals("asc", StringComparison.OrdinalIgnoreCase)
                || d.Equals("desc", StringComparison.OrdinalIgnoreCase))
            .WithMessage("sortDir باید asc یا desc باشد.");
        RuleFor(x => x.Queue)
            .Must(q => q is null || q.Equals("mine", StringComparison.OrdinalIgnoreCase)
                || q.Equals("pool", StringComparison.OrdinalIgnoreCase))
            .WithMessage("queue باید mine یا pool باشد.");
    }
}
