using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using ContractPlatform.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.ContractRequests.Queries.SearchAdminContractRequests;

public sealed class SearchAdminContractRequestsQueryHandler(
    IAppDbContext db) : IRequestHandler<SearchAdminContractRequestsQuery, BaseResult<PagedResult<AdminContractRequestDto>>>
{
    public async Task<BaseResult<PagedResult<AdminContractRequestDto>>> Handle(
        SearchAdminContractRequestsQuery request,
        CancellationToken cancellationToken)
    {
        var query =
            from r in db.ContractRequests.IgnoreQueryFilters().AsNoTracking()
            join requester in db.Parties.IgnoreQueryFilters().AsNoTracking() on r.RequesterPartyId equals requester.Id
            join target in db.Parties.IgnoreQueryFilters().AsNoTracking() on r.TargetPartyId equals target.Id
            join tenant in db.Tenants.AsNoTracking() on requester.TenantId equals tenant.Id
            select new { r, requester, target, tenant };

        if (request.TenantId is Guid tenantId)
            query = query.Where(x => x.tenant.Id == tenantId);
        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<ContractRequestStatus>(request.Status, true, out var status))
            query = query.Where(x => x.r.Status == status);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(x =>
                x.tenant.Name.Contains(term) ||
                x.tenant.Code.Contains(term) ||
                x.requester.Name.Contains(term) ||
                x.target.Name.Contains(term) ||
                x.r.PartyTypeContractRule.ContractType.Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var sortBy = request.SortBy?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            query = query.OrderByDescending(x => x.r.CreatedAt);
        }
        else
        {
            var descending = string.IsNullOrWhiteSpace(request.SortDir) || !ListPaging.IsAscending(request.SortDir);
            query = sortBy switch
            {
                "tenantname" => descending
                    ? query.OrderByDescending(x => x.tenant.Name)
                    : query.OrderBy(x => x.tenant.Name),
                "requestername" => descending
                    ? query.OrderByDescending(x => x.requester.Name)
                    : query.OrderBy(x => x.requester.Name),
                "targetname" => descending
                    ? query.OrderByDescending(x => x.target.Name)
                    : query.OrderBy(x => x.target.Name),
                "contracttype" => descending
                    ? query.OrderByDescending(x => x.r.PartyTypeContractRule.ContractType)
                    : query.OrderBy(x => x.r.PartyTypeContractRule.ContractType),
                "status" => descending
                    ? query.OrderByDescending(x => x.r.Status)
                    : query.OrderBy(x => x.r.Status),
                "createdat" => descending
                    ? query.OrderByDescending(x => x.r.CreatedAt)
                    : query.OrderBy(x => x.r.CreatedAt),
                _ => query.OrderByDescending(x => x.r.CreatedAt)
            };
        }

        var (page, pageSize) = ListPaging.Normalize(request.Page, request.PageSize);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new AdminContractRequestDto(
                x.r.Id,
                x.tenant.Id,
                x.tenant.Name,
                x.tenant.Code,
                x.r.RequesterPartyId,
                x.requester.Name,
                x.r.TargetPartyId,
                x.target.Name,
                x.r.PartyTypeContractRule.ContractType,
                x.r.Status.ToString(),
                x.r.RejectionReason,
                x.r.ResultingContractId,
                x.r.CreatedAt))
            .ToListAsync(cancellationToken);

        return BaseResult.Ok(new PagedResult<AdminContractRequestDto>(items, total, page, pageSize));
    }
}
