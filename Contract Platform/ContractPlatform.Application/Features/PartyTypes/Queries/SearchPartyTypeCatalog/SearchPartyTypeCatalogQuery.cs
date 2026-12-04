using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.PartyTypes.Queries.SearchPartyTypeCatalog;

public sealed record SearchPartyTypeCatalogQuery(
    Guid TenantId,
    int Page = 1,
    int PageSize = 20,
    string? SortBy = null,
    string? SortDir = null,
    string? Search = null) : IRequest<BaseResult<PagedResult<PartyTypeDto>>>;

public sealed class SearchPartyTypeCatalogQueryValidator : AbstractValidator<SearchPartyTypeCatalogQuery>
{
    public SearchPartyTypeCatalogQueryValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
