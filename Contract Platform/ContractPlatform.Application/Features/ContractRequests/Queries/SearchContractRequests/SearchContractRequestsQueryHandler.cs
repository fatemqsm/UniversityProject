using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.ContractRequests.Queries.SearchContractRequests;

public sealed class SearchContractRequestsQueryHandler(IAppDbContext db, ICurrentUser user)
    : IRequestHandler<SearchContractRequestsQuery, BaseResult<PagedResult<ContractRequestDto>>>
{
    private static readonly ContractRequestStatus[] OpenStatuses =
    [
        ContractRequestStatus.Submitted,
        ContractRequestStatus.UnderReview,
        ContractRequestStatus.AwaitingRequesterInfo
    ];

    public async Task<BaseResult<PagedResult<ContractRequestDto>>> Handle(
        SearchContractRequestsQuery request,
        CancellationToken cancellationToken)
    {
        var query = from r in db.ContractRequests.AsNoTracking()
                    join requester in db.Parties.AsNoTracking() on r.RequesterPartyId equals requester.Id
                    join target in db.Parties.AsNoTracking() on r.TargetPartyId equals target.Id
                    select new { r, requester, target };

        if (!user.Has(Domain.PermissionCatalog.ContractRequestsViewAll))
        {
            var partyIds = user.PartyIds;
            query = query.Where(x => partyIds.Contains(x.r.RequesterPartyId) || partyIds.Contains(x.r.TargetPartyId));
            query = query.Where(x => x.r.Status != ContractRequestStatus.Draft || partyIds.Contains(x.r.RequesterPartyId));
        }

        if (!string.IsNullOrWhiteSpace(request.Queue))
        {
            var partyIds = user.PartyIds;
            if (request.Queue.Equals("mine", StringComparison.OrdinalIgnoreCase))
                query = query.Where(x => partyIds.Contains(x.r.RequesterPartyId));
            else if (request.Queue.Equals("pool", StringComparison.OrdinalIgnoreCase))
                query = query.Where(x => partyIds.Contains(x.r.TargetPartyId));

            if (string.IsNullOrWhiteSpace(request.Status))
                query = query.Where(x => OpenStatuses.Contains(x.r.Status));
        }

        if (!string.IsNullOrWhiteSpace(request.Status)
            && Enum.TryParse<ContractRequestStatus>(request.Status, true, out var status))
            query = query.Where(x => x.r.Status == status);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(x =>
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
                "status" => descending
                    ? query.OrderByDescending(x => x.r.Status)
                    : query.OrderBy(x => x.r.Status),
                "contracttype" or "type" => descending
                    ? query.OrderByDescending(x => x.r.PartyTypeContractRule.ContractType)
                    : query.OrderBy(x => x.r.PartyTypeContractRule.ContractType),
                "requestername" => descending
                    ? query.OrderByDescending(x => x.requester.Name)
                    : query.OrderBy(x => x.requester.Name),
                "targetname" => descending
                    ? query.OrderByDescending(x => x.target.Name)
                    : query.OrderBy(x => x.target.Name),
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
            .Select(x => new ContractRequestDto(
                x.r.Id, x.r.RequesterPartyId, x.requester.Name, x.r.TargetPartyId, x.target.Name,
                x.r.PartyTypeContractRule.ContractType, x.r.Status.ToString(), x.r.RejectionReason,
                x.r.ResultingContractId, x.r.CreatedAt, x.r.TemplateId, x.r.TemplateVersionId,
                x.r.RequiresPayment, x.r.RequesterManagesContract, x.r.PaymentResponsibility))
            .ToListAsync(cancellationToken);

        return BaseResult.Ok(new PagedResult<ContractRequestDto>(items, total, page, pageSize));
    }
}
