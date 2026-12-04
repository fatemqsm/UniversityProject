using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Tenants.Dtos;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.Tenants.Queries.SearchTenants;

public sealed record SearchTenantsQuery(
    int Page = 1,
    int PageSize = 20,
    string? SortBy = null,
    string? SortDir = null,
    string? Search = null,
    bool? IsActive = null) : IRequest<BaseResult<PagedResult<TenantDto>>>;

public sealed class SearchTenantsQueryValidator : AbstractValidator<SearchTenantsQuery>
{
    public SearchTenantsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
