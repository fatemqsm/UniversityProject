using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Tenants.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Tenants.Queries.LookupTenants;

public sealed class LookupTenantsQueryHandler(
    IAppDbContext db) : IRequestHandler<LookupTenantsQuery, BaseResult<LookupResult<TenantDto>>>
{
    public async Task<BaseResult<LookupResult<TenantDto>>> Handle(LookupTenantsQuery request, CancellationToken cancellationToken)
    {
        var query = db.Tenants.AsNoTracking().AsQueryable();

        if (request.IsActive is bool isActive)
            query = query.Where(t => t.IsActive == isActive);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(t => t.Name.Contains(term) || t.Code.Contains(term));
        }

        var take = ListPaging.NormalizeTake(request.Take);
        var rows = await query
            .OrderBy(t => t.Name)
            .Take(take + 1)
            .Select(t => new TenantDto(t.Id, t.Name, t.Code, t.IsActive))
            .ToListAsync(cancellationToken);

        var hasMore = rows.Count > take;
        return BaseResult.Ok(new LookupResult<TenantDto>(hasMore ? rows.Take(take).ToList() : rows, hasMore));
    }
}
