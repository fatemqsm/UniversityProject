using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Parties.Queries.LookupTenantParties;

public sealed class LookupTenantPartiesQueryHandler(IAppDbContext db, ICurrentUser currentUser)
    : IRequestHandler<LookupTenantPartiesQuery, BaseResult<LookupResult<TenantPartyLookupDto>>>
{
    public async Task<BaseResult<LookupResult<TenantPartyLookupDto>>> Handle(
        LookupTenantPartiesQuery request,
        CancellationToken cancellationToken)
    {
        // Same scope as creating a user: a tenant admin sees only its own tenant.
        currentUser.EnsureTenantScope(request.TenantId, Domain.PermissionCatalog.SystemUsersManage);

        var query = db.Parties.IgnoreQueryFilters().AsNoTracking()
            .Where(p => p.TenantId == request.TenantId && p.IsActive);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.NormalizeForSearch();
            if (term.Length == 0)
                return BaseResult.Ok(new LookupResult<TenantPartyLookupDto>([], false));

            query = query.Where(SearchText.ContainsNormalized<Party>(term, p => p.Name));
        }

        var take = ListPaging.NormalizeTake(request.Take, defaultTake: 100, maxTake: 100);
        var rows = await query
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id)
            .Take(take + 1)
            .Select(p => new TenantPartyLookupDto(p.Id, p.Name, p.PartyType.Code, p.PartyType.Name))
            .ToListAsync(cancellationToken);

        var hasMore = rows.Count > take;
        return BaseResult.Ok(new LookupResult<TenantPartyLookupDto>(
            hasMore ? rows.Take(take).ToList() : rows,
            hasMore));
    }
}
