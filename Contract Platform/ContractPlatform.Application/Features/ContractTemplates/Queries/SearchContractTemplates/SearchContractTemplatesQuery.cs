using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.ContractTemplates.Queries.SearchContractTemplates;

/// <param name="Page">شمارهٔ صفحه، از ۱.</param>
/// <param name="PageSize">تعداد موارد هر صفحه.</param>
/// <param name="SortBy">نام فیلد مرتب‌سازی نتایج.</param>
/// <param name="SortDir">جهت مرتب‌سازی، با مقدار asc برای ترتیب صعودی.</param>
/// <param name="Search">عبارت جست‌وجو برای محدود کردن نتایج.</param>
/// <param name="PartyTypeCode">کد نوع طرف قرارداد.</param>
/// <param name="Status">وضعیت رکورد.</param>
/// <param name="Scope">دامنهٔ دسترسی یا کاربرد.</param>
public sealed record SearchContractTemplatesQuery(
    int Page = 1,
    int PageSize = 20,
    string? SortBy = null,
    string? SortDir = null,
    string? Search = null,
    string? PartyTypeCode = null,
    string? Status = null,
    string? Scope = null) : IRequest<BaseResult<PagedResult<ContractTemplateListItemDto>>>;

public sealed class SearchContractTemplatesQueryValidator : AbstractValidator<SearchContractTemplatesQuery>
{
    public SearchContractTemplatesQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
