using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Parties.Queries.LookupParties;

public sealed class LookupPartiesQueryHandler(IAppDbContext db, ICurrentUser currentUser)
    : IRequestHandler<LookupPartiesQuery, BaseResult<LookupResult<LookupPartiesQueryResult>>>
{
    public async Task<BaseResult<LookupResult<LookupPartiesQueryResult>>> Handle(LookupPartiesQuery request, CancellationToken cancellationToken)
    {
        var query = db.Parties.AsNoTracking().Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.NormalizeForSearch();
            if (term.Length == 0)
                return BaseResult.Ok(new LookupResult<LookupPartiesQueryResult>([], false));

            query = query.Where(SearchText.ContainsNormalized<Party>(
                term,
                p => p.Name));
        }

        var allowedPartyTypes = await db.PartyTypeContractRules
            .Where(r => r.FromPartyType.Code == currentUser.PartyTypeCode)
            .Select(r => r.ToPartyTypeId)
            .ToListAsync(cancellationToken);

        var skip = Math.Max(0, request.Skip ?? 0);
        var take = ListPaging.NormalizeTake(request.Take);
        var rows = await query
            .Where(p => allowedPartyTypes.Contains(p.PartyTypeId) && p.TenantId == currentUser.TenantId)
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id)
            .Skip(skip)
            .Take(take + 1)
            .Select(p => new LookupPartiesQueryResult(
                p.Id,
                p.Name))
            .ToListAsync(cancellationToken);

        var hasMore = rows.Count > take;
        return BaseResult.Ok(new LookupResult<LookupPartiesQueryResult>(hasMore ? rows.Take(take).ToList() : rows, hasMore));
    }
}
