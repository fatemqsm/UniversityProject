using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Contracts;
using ContractPlatform.Domain.DomainServices;
using ContractPlatform.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Contracts.Queries.SearchContracts;

public sealed class SearchContractsQueryHandler(IAppDbContext db, ICurrentUser user)
    : IRequestHandler<SearchContractsQuery, BaseResult<PagedResult<ContractListItemDto>>>
{
    public async Task<BaseResult<PagedResult<ContractListItemDto>>> Handle(
        SearchContractsQuery request,
        CancellationToken cancellationToken)
    {
        var query =
            from c in db.Contracts.AsNoTracking()
            join requester in db.Parties.AsNoTracking() on c.RequesterPartyId equals requester.Id
            join target in db.Parties.AsNoTracking() on c.TargetPartyId equals target.Id
            join version in db.ContractVersions.AsNoTracking() on c.CurrentVersionId equals version.Id
            select new { c, requester, target, version };

        if (!user.Has(Domain.PermissionCatalog.ContractsViewAll))
        {
            var partyIds = user.PartyIds;
            query = query.Where(x => partyIds.Contains(x.c.RequesterPartyId) || partyIds.Contains(x.c.TargetPartyId));
        }

        if (!string.IsNullOrWhiteSpace(request.Status) && Enum.TryParse<ContractStatus>(request.Status, true, out var status))
        {
            query = query.Where(x => x.c.Status == status);
        }
        else
        {
            query = query.Where(x =>
                x.c.Status == ContractStatus.Active
                || x.c.Status == ContractStatus.Signed
                || x.c.Status == ContractStatus.Final
                || x.c.Status == ContractStatus.PendingInvoice
                || x.c.Status == ContractStatus.PendingPayment
                || x.c.Status == ContractStatus.PendingSignature
                || x.c.Status == ContractStatus.PartiallySigned);
        }

        if (ContractDateRules.TryParse(request.ExpirationFrom, out var expirationFrom) && expirationFrom is not null)
            query = query.Where(x => x.c.EffectiveTo != null && x.c.EffectiveTo.CompareTo(expirationFrom) >= 0);
        if (ContractDateRules.TryParse(request.ExpirationTo, out var expirationTo) && expirationTo is not null)
            query = query.Where(x => x.c.EffectiveTo != null && x.c.EffectiveTo.CompareTo(expirationTo) <= 0);

        var now = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(request.ExpirationStatus)
            && Enum.TryParse<ContractExpirationStatus>(request.ExpirationStatus, true, out var expirationStatus))
        {
            var periods = await query
                .Select(x => new { x.c.Id, x.c.EffectiveFrom, x.c.EffectiveTo })
                .ToListAsync(cancellationToken);
            var matchedIds = periods
                .Where(x => ContractExpirationRules.Resolve(x.EffectiveFrom, x.EffectiveTo, now) == expirationStatus)
                .Select(x => x.Id)
                .ToList();
            query = query.Where(x => matchedIds.Contains(x.c.Id));
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(x =>
                x.c.ContractNumber.Contains(term) ||
                x.requester.Name.Contains(term) ||
                x.target.Name.Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var sortBy = request.SortBy?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            query = query.OrderByDescending(x => x.c.CreatedAt);
        }
        else
        {
            var descending = string.IsNullOrWhiteSpace(request.SortDir) || !ListPaging.IsAscending(request.SortDir);
            query = sortBy switch
            {
                "contractnumber" => descending
                    ? query.OrderByDescending(x => x.c.ContractNumber)
                    : query.OrderBy(x => x.c.ContractNumber),
                "currentversion" => descending
                    ? query.OrderByDescending(x => x.version.VersionNumber)
                    : query.OrderBy(x => x.version.VersionNumber),
                "effectivefrom" => descending
                    ? query.OrderByDescending(x => x.c.EffectiveFrom)
                    : query.OrderBy(x => x.c.EffectiveFrom),
                "effectiveto" => descending
                    ? query.OrderByDescending(x => x.c.EffectiveTo)
                    : query.OrderBy(x => x.c.EffectiveTo),
                "status" => descending
                    ? query.OrderByDescending(x => x.c.Status)
                    : query.OrderBy(x => x.c.Status),
                "createdat" => descending
                    ? query.OrderByDescending(x => x.c.CreatedAt)
                    : query.OrderBy(x => x.c.CreatedAt),
                _ => query.OrderByDescending(x => x.c.CreatedAt)
            };
        }

        var (page, pageSize) = ListPaging.Normalize(request.Page, request.PageSize);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new ContractListItemDto(
                x.c.Id, x.c.ContractNumber, x.c.Status.ToString(),
                x.requester.Name, x.target.Name, x.version.VersionNumber, x.c.CreatedAt,
                x.c.EffectiveFrom, x.c.EffectiveTo))
            .ToListAsync(cancellationToken);

        return BaseResult.Ok(new PagedResult<ContractListItemDto>(
            items.Select(x => x with
            {
                ExpirationStatus = ContractExpirationRules.Resolve(x.EffectiveFrom, x.EffectiveTo, now)?.ToString()
            }).ToList(),
            total,
            page,
            pageSize));
    }
}
