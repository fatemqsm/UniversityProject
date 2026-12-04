using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Contracts.Dtos;
using ContractPlatform.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Contracts.Queries.SearchAdminContracts;

// Every tenant's contracts for a platform admin (System.Contracts.View, which has no tenant of its own):
// the tenant filter is replaced by the optional explicit TenantId.
public sealed class SearchAdminContractsQueryHandler(IAppDbContext db)
    : IRequestHandler<SearchAdminContractsQuery, BaseResult<PagedResult<AdminContractDto>>>
{
    public async Task<BaseResult<PagedResult<AdminContractDto>>> Handle(
        SearchAdminContractsQuery request,
        CancellationToken cancellationToken)
    {
        var query =
            from c in db.Contracts.IgnoreQueryFilters().AsNoTracking()
            join requester in db.Parties.IgnoreQueryFilters().AsNoTracking() on c.RequesterPartyId equals requester.Id
            join target in db.Parties.IgnoreQueryFilters().AsNoTracking() on c.TargetPartyId equals target.Id
            join tenant in db.Tenants.AsNoTracking() on requester.TenantId equals tenant.Id
            select new { c, requester, target, tenant };

        if (request.TenantId is Guid tenantId)
            query = query.Where(x => x.tenant.Id == tenantId);
        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<ContractStatus>(request.Status, true, out var status))
            query = query.Where(x => x.c.Status == status);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(x =>
                x.c.ContractNumber.Contains(term) ||
                x.c.ContractType.Contains(term) ||
                x.tenant.Name.Contains(term) ||
                x.requester.Name.Contains(term) ||
                x.target.Name.Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var descending = string.IsNullOrWhiteSpace(request.SortDir) || !ListPaging.IsAscending(request.SortDir);
        query = request.SortBy?.Trim().ToLowerInvariant() switch
        {
            "contractnumber" => descending ? query.OrderByDescending(x => x.c.ContractNumber) : query.OrderBy(x => x.c.ContractNumber),
            "tenantname" => descending ? query.OrderByDescending(x => x.tenant.Name) : query.OrderBy(x => x.tenant.Name),
            "requestername" => descending ? query.OrderByDescending(x => x.requester.Name) : query.OrderBy(x => x.requester.Name),
            "targetname" => descending ? query.OrderByDescending(x => x.target.Name) : query.OrderBy(x => x.target.Name),
            "status" => descending ? query.OrderByDescending(x => x.c.Status) : query.OrderBy(x => x.c.Status),
            "createdat" => descending ? query.OrderByDescending(x => x.c.CreatedAt) : query.OrderBy(x => x.c.CreatedAt),
            _ => query.OrderByDescending(x => x.c.CreatedAt)
        };

        var (page, pageSize) = ListPaging.Normalize(request.Page, request.PageSize);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new AdminContractDto(
                x.c.Id,
                x.tenant.Id,
                x.tenant.Name,
                x.tenant.Code,
                x.c.ContractNumber,
                x.c.ContractType,
                x.c.Status.ToString(),
                x.requester.Name,
                x.target.Name,
                x.c.EffectiveFrom,
                x.c.EffectiveTo,
                x.c.CreatedAt))
            .ToListAsync(cancellationToken);

        return BaseResult.Ok(new PagedResult<AdminContractDto>(items, total, page, pageSize));
    }
}
