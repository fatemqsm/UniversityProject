using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Users.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Users.Queries.SearchTenantUsers;

public sealed class SearchTenantUsersQueryHandler(
    IAppDbContext db,
    ICurrentUser currentUser) : IRequestHandler<SearchTenantUsersQuery, BaseResult<PagedResult<AdminUserDto>>>
{
    public async Task<BaseResult<PagedResult<AdminUserDto>>> Handle(SearchTenantUsersQuery request, CancellationToken cancellationToken)
    {
        currentUser.EnsureTenantScope(request.TenantId, Domain.PermissionCatalog.SystemUsersView);

        var query = db.Users.IgnoreQueryFilters().AsNoTracking()
            .Where(x => x.PartyId != null && x.Party!.TenantId == request.TenantId);

        if (request.IsActive is bool isActive)
            query = query.Where(x => x.IsActive == isActive);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(x =>
                x.DisplayName.Contains(term) ||
                x.Party!.Name.Contains(term) ||
                x.Username.Contains(term) ||
                x.Email.Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var sortBy = request.SortBy?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            query = query.OrderByDescending(x => x.CreatedAt);
        }
        else
        {
            var descending = string.IsNullOrWhiteSpace(request.SortDir) || !ListPaging.IsAscending(request.SortDir);
            query = sortBy switch
            {
                "displayname" => descending
                    ? query.OrderByDescending(x => x.DisplayName)
                    : query.OrderBy(x => x.DisplayName),
                "username" => descending
                    ? query.OrderByDescending(x => x.Username)
                    : query.OrderBy(x => x.Username),
                "email" => descending
                    ? query.OrderByDescending(x => x.Email)
                    : query.OrderBy(x => x.Email),
                "partyname" => descending
                    ? query.OrderByDescending(x => x.Party!.Name)
                    : query.OrderBy(x => x.Party!.Name),
                "partytype" => descending
                    ? query.OrderByDescending(x => x.Party!.PartyType.Name)
                    : query.OrderBy(x => x.Party!.PartyType.Name),
                "isactive" => descending
                    ? query.OrderByDescending(x => x.IsActive)
                    : query.OrderBy(x => x.IsActive),
                _ => query.OrderBy(x => x.DisplayName)
            };
        }

        var (page, pageSize) = ListPaging.Normalize(request.Page, request.PageSize);
        var items = await AdminUserMapper.Project(
                query.Skip((page - 1) * pageSize).Take(pageSize))
            .ToListAsync(cancellationToken);

        return BaseResult.Ok(new PagedResult<AdminUserDto>(items, total, page, pageSize));
    }
}
