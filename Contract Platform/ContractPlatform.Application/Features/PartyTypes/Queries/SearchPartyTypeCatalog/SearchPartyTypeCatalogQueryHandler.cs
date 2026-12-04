using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.PartyTypes.Queries.SearchPartyTypeCatalog;

public sealed class SearchPartyTypeCatalogQueryHandler(
    IAppDbContext db) : IRequestHandler<SearchPartyTypeCatalogQuery, BaseResult<PagedResult<PartyTypeDto>>>
{
    public async Task<BaseResult<PagedResult<PartyTypeDto>>> Handle(
        SearchPartyTypeCatalogQuery request,
        CancellationToken cancellationToken)
    {
        var query = PartyTypeResolver.OfTenant(db, request.TenantId).AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(t =>
                t.Name.Contains(term) ||
                t.Code.Contains(term) ||
                (t.Description != null && t.Description.Contains(term)));
        }

        var total = await query.CountAsync(cancellationToken);
        var sortBy = request.SortBy?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            query = query.OrderByDescending(t => t.CreatedAt).ThenBy(t => t.Name);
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
                "description" => descending
                    ? query.OrderByDescending(t => t.Description)
                    : query.OrderBy(t => t.Description),
                "displayorder" => descending
                    ? query.OrderByDescending(t => t.DisplayOrder)
                    : query.OrderBy(t => t.DisplayOrder),
                "isactive" => descending
                    ? query.OrderByDescending(t => t.IsActive)
                    : query.OrderBy(t => t.IsActive),
                _ => query.OrderBy(t => t.DisplayOrder).ThenBy(t => t.Name)
            };
        }

        var (page, pageSize) = ListPaging.Normalize(request.Page, request.PageSize);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new PartyTypeDto(t.Id, t.Code, t.Name, t.Description, t.DisplayOrder, t.IsActive))
            .ToListAsync(cancellationToken);

        return BaseResult.Ok(new PagedResult<PartyTypeDto>(items, total, page, pageSize));
    }
}
