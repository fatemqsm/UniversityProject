using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.Parties.Queries.SearchParties;

public sealed record PartyListItemDto(Guid Id, string Name, PartyTypeDto PartyType, string? Email);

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
