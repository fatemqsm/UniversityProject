using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.ContractTemplates.Queries.SearchContractTemplates;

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
