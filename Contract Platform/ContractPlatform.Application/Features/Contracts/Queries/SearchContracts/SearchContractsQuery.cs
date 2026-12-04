using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Contracts;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.Contracts.Queries.SearchContracts;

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
