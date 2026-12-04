using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Users.Dtos;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.Users.Queries.SearchTenantUsers;

public sealed record SearchTenantUsersQuery(
    Guid TenantId,
    int Page = 1,
    int PageSize = 20,
    string? SortBy = null,
    string? SortDir = null,
    string? Search = null,
    bool? IsActive = null) : IRequest<BaseResult<PagedResult<AdminUserDto>>>;

public sealed class SearchTenantUsersQueryValidator : AbstractValidator<SearchTenantUsersQuery>
{
    public SearchTenantUsersQueryValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
