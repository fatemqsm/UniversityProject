using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Parties;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using ContractPlatform.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Parties.Queries.SearchTenantParties;

public sealed class SearchTenantPartiesQueryHandler(IAppDbContext db, ICurrentUser currentUser)
    : IRequestHandler<SearchTenantPartiesQuery, BaseResult<PagedResult<PartyDto>>>
{
    public async Task<BaseResult<PagedResult<PartyDto>>> Handle(
        SearchTenantPartiesQuery request,
        CancellationToken cancellationToken)
    {
        currentUser.EnsureTenantScope(request.TenantId, Domain.PermissionCatalog.SystemPartiesManage);

        var query = db.Parties.IgnoreQueryFilters().AsNoTracking()
            .Where(p => p.TenantId == request.TenantId);

        if (request.IsActive is bool isActive)
            query = query.Where(p => p.IsActive == isActive);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.NormalizeForSearch();
            if (term.Length == 0)
            {
                var (emptyPage, emptySize) = ListPaging.Normalize(request.Page, request.PageSize);
                return BaseResult.Ok(new PagedResult<PartyDto>([], 0, emptyPage, emptySize));
            }

            query = query.Where(SearchText.ContainsNormalized<Party>(term, p => p.Name));
        }

        var total = await query.CountAsync(cancellationToken);
        var sortBy = request.SortBy?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            query = query.OrderBy(p => p.Name);
        }
        else
        {
            var descending = string.IsNullOrWhiteSpace(request.SortDir) || !ListPaging.IsAscending(request.SortDir);
            query = sortBy switch
            {
                "name" => descending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
                "partytype" => descending
                    ? query.OrderByDescending(p => p.PartyType.Name)
                    : query.OrderBy(p => p.PartyType.Name),
                "phone" => descending ? query.OrderByDescending(p => p.Phone) : query.OrderBy(p => p.Phone),
                "isactive" => descending ? query.OrderByDescending(p => p.IsActive) : query.OrderBy(p => p.IsActive),
                _ => query.OrderBy(p => p.Name)
            };
        }

        var (page, pageSize) = ListPaging.Normalize(request.Page, request.PageSize);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PartyDto(
                p.Id,
                p.Name,
                new PartyTypeDto(p.PartyType.Id, p.PartyType.Code, p.PartyType.Name),
                p.NationalId,
                p.Users.OrderBy(u => u.CreatedAt).Select(u => u.Email).FirstOrDefault(),
                p.Phone,
                p.IsActive,
                p.BaleWalletId != null && p.BaleWalletId != ""))
            .ToListAsync(cancellationToken);

        return BaseResult.Ok(new PagedResult<PartyDto>(items, total, page, pageSize));
    }
}
