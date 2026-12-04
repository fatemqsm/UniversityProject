using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Parties;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.Parties.Queries.SearchTenantParties;

public sealed record SearchTenantPartiesQuery(
    Guid TenantId,
    int Page = 1,
    int PageSize = 20,
    string? SortBy = null,
    string? SortDir = null,
    string? Search = null,
    bool? IsActive = null) : IRequest<BaseResult<PagedResult<PartyDto>>>;

public sealed class SearchTenantPartiesQueryValidator : AbstractValidator<SearchTenantPartiesQuery>
{
    public SearchTenantPartiesQueryValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
