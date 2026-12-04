using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypeContractRules.Dtos;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.PartyTypeContractRules.Queries.SearchPartyTypeContractRules;

public sealed record SearchPartyTypeContractRulesQuery(
    Guid TenantId,
    int Page = 1,
    int PageSize = 20,
    string? SortBy = null,
    string? SortDir = null,
    string? Search = null) : IRequest<BaseResult<PagedResult<PartyTypeContractRuleDto>>>;

public sealed class SearchPartyTypeContractRulesQueryValidator : AbstractValidator<SearchPartyTypeContractRulesQuery>
{
    public SearchPartyTypeContractRulesQueryValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
