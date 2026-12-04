using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Tenants.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Tenants.Queries.SearchTenants;

public sealed class SearchTenantsQueryHandler(
    IAppDbContext db) : IRequestHandler<SearchTenantsQuery, BaseResult<PagedResult<TenantDto>>>
{
    public async Task<BaseResult<PagedResult<TenantDto>>> Handle(SearchTenantsQuery request, CancellationToken cancellationToken)
    {
        var query = db.Tenants.AsNoTracking().AsQueryable();

        if (request.IsActive is bool isActive)
            query = query.Where(t => t.IsActive == isActive);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(t => t.Name.Contains(term) || t.Code.Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var sortBy = request.SortBy?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            query = query.OrderByDescending(t => t.CreatedAt);
        }
        else
        {
            var descending = string.IsNullOrWhiteSpace(request.SortDir) || !ListPaging.IsAscending(request.SortDir);
            query = sortBy switch
            {
                "name" => descending
                    ? query.OrderByDescending(t => t.Name)
                    : query.OrderBy(t => t.Name),
                "code" => descending
                    ? query.OrderByDescending(t => t.Code)
                    : query.OrderBy(t => t.Code),
                "isactive" => descending
                    ? query.OrderByDescending(t => t.IsActive)
                    : query.OrderBy(t => t.IsActive),
                _ => query.OrderBy(t => t.Name)
            };
        }

        var (page, pageSize) = ListPaging.Normalize(request.Page, request.PageSize);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TenantDto(t.Id, t.Name, t.Code, t.IsActive))
            .ToListAsync(cancellationToken);

        return BaseResult.Ok(new PagedResult<TenantDto>(items, total, page, pageSize));
    }
}
