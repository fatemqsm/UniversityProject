using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Contracts;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.Contracts.Queries.SearchContracts;

/// <param name="Page">شمارهٔ صفحه، از ۱.</param>
/// <param name="PageSize">تعداد قراردادها در هر صفحه، حداکثر ۱۰۰. مقدار صفر یا منفی با ۲۰ جایگزین می‌شود.</param>
/// <param name="SortBy">فیلد مرتب‌سازی از میان contractNumber، currentVersion، effectiveFrom، effectiveTo، status و createdAt. پیش‌فرض تاریخ ایجاد به ترتیب نزولی است.</param>
/// <param name="SortDir">جهت مرتب‌سازی فیلد انتخاب‌شده. مقدار asc صعودی است و پیش‌فرض نزولی است.</param>
/// <param name="Search">عبارت جست‌وجو در شمارهٔ قرارداد یا نام هر یک از طرفین.</param>
/// <param name="Status">فیلتر وضعیت قرارداد. بدون وضعیت معتبر، نتایج به وضعیت‌های پیش‌فرض جست‌وجو محدود می‌شوند.</param>
/// <param name="ExpirationStatus">فیلتر وضعیت اعتبار زمانی بر اساس تاریخ‌های شروع و پایان قرارداد.</param>
/// <param name="ExpirationFrom">حد پایین شامل تاریخ پایان اعتبار قرارداد.</param>
/// <param name="ExpirationTo">حد بالای شامل تاریخ پایان اعتبار قرارداد.</param>
public sealed record SearchContractsQuery(
    int Page = 1,
    int PageSize = 20,
    string? SortBy = null,
    string? SortDir = null,
    string? Search = null,
    string? Status = null,
    string? ExpirationStatus = null,
    string? ExpirationFrom = null,
    string? ExpirationTo = null) : IRequest<BaseResult<PagedResult<ContractListItemDto>>>;

public sealed class SearchContractsQueryValidator : AbstractValidator<SearchContractsQuery>
{
    public SearchContractsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
