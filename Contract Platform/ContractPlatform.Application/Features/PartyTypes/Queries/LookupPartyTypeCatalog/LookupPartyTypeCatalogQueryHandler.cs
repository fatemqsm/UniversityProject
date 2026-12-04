using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using ContractPlatform.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.PartyTypes.Queries.LookupPartyTypeCatalog;

public sealed class LookupPartyTypeCatalogQueryHandler(
    IAppDbContext db,
    ICurrentUser currentUser) : IRequestHandler<LookupPartyTypeCatalogQuery, BaseResult<LookupResult<PartyTypeLookupDto>>>
{
    public async Task<BaseResult<LookupResult<PartyTypeLookupDto>>> Handle(
        LookupPartyTypeCatalogQuery request,
        CancellationToken cancellationToken)
    {
        // Read-only; a tenant user admin needs its own tenant's types for the user and party forms.
        currentUser.EnsureTenantScope(request.TenantId, PermissionCatalog.SystemPartyTypesView);

        var query = PartyTypeResolver.OfTenant(db, request.TenantId).AsNoTracking();

        // Active only by default; optional IsActive overrides.
        if (request.IsActive is bool isActive)
            query = query.Where(t => t.IsActive == isActive);
        else
            query = query.Where(t => t.IsActive);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(t =>
                t.Name.Contains(term) ||
                t.Code.Contains(term) ||
                (t.Description != null && t.Description.Contains(term)));
        }

        var take = ListPaging.NormalizeTake(request.Take);
        var rows = await query
            .OrderBy(t => t.DisplayOrder)
            .ThenBy(t => t.Name)
            .Take(take + 1)
            .Select(t => new PartyTypeLookupDto(t.Id, t.Code, t.Name, t.IsActive))
            .ToListAsync(cancellationToken);

        var hasMore = rows.Count > take;
        return BaseResult.Ok(new LookupResult<PartyTypeLookupDto>(hasMore ? rows.Take(take).ToList() : rows, hasMore));
    }
}
