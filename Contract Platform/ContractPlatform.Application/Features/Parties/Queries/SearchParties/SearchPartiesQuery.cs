using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.Parties.Queries.SearchParties;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="Name">نام رکورد.</param>
/// <param name="PartyType">اطلاعات نوع طرف قرارداد.</param>
/// <param name="Email">نشانی ایمیل.</param>
public sealed record PartyListItemDto(Guid Id, string Name, PartyTypeDto PartyType, string? Email);

/// <param name="Page">شمارهٔ صفحه، از ۱.</param>
/// <param name="PageSize">تعداد موارد هر صفحه.</param>
/// <param name="SortBy">نام فیلد مرتب‌سازی نتایج.</param>
/// <param name="SortDir">جهت مرتب‌سازی، با مقدار asc برای ترتیب صعودی.</param>
/// <param name="Search">عبارت جست‌وجو برای محدود کردن نتایج.</param>
/// <param name="PartyTypeCode">کد نوع طرف قرارداد.</param>
public sealed record SearchPartiesQuery(
    int Page = 1,
    int PageSize = 20,
    string? SortBy = null,
    string? SortDir = null,
    string? Search = null,
    string? PartyTypeCode = null) : IRequest<BaseResult<PagedResult<PartyListItemDto>>>;

public sealed class SearchPartiesQueryValidator : AbstractValidator<SearchPartiesQuery>
{
    public SearchPartiesQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
