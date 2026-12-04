using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Contracts.Dtos;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.Contracts.Queries.SearchAdminContracts;

public sealed record SearchAdminContractsQuery(
    Guid? TenantId = null,
    string? Status = null,
    int Page = 1,
    int PageSize = 20,
    string? SortBy = null,
    string? SortDir = null,
    string? Search = null) : IRequest<BaseResult<PagedResult<AdminContractDto>>>;

public sealed class SearchAdminContractsQueryValidator : AbstractValidator<SearchAdminContractsQuery>
{
    public SearchAdminContractsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
