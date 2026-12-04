using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using ContractPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.PartyTypes;

internal static class PartyTypeResolver
{
    /// <summary>
    /// An explicitly chosen tenant's party types, for callers without that tenant in
    /// <see cref="ICurrentUser"/> (platform-admin handlers, SSO sign-up). Tenant users rely on the query filter.
    /// </summary>
    public static IQueryable<PartyType> OfTenant(IAppDbContext db, Guid tenantId)
        => db.PartyTypes.IgnoreQueryFilters().Where(t => t.TenantId == tenantId);

    public static Task<List<PartyTypeDto>> ListActiveAsync(IAppDbContext db, CancellationToken cancellationToken)
        => Project(db.PartyTypes.AsNoTracking().Where(t => t.IsActive))
            .ToListAsync(cancellationToken);

    public static Task<List<PartyTypeDto>> ListAllAsync(IAppDbContext db, Guid tenantId, CancellationToken cancellationToken)
        => Project(OfTenant(db, tenantId).AsNoTracking())
            .ToListAsync(cancellationToken);

    private static IQueryable<PartyTypeDto> Project(IQueryable<PartyType> types)
        => types
            .OrderBy(t => t.DisplayOrder)
            .ThenBy(t => t.Name)
            .Select(t => new PartyTypeDto(t.Id, t.Code, t.Name, t.Description, t.DisplayOrder, t.IsActive));

    public static async Task<PartyType> GetActiveAsync(IAppDbContext db, int id, CancellationToken cancellationToken)
    {
        var type = await db.PartyTypes.AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
            ?? throw new NotFoundException("نوع طرف قرارداد یافت نشد.");
        type.EnsureActive();
        return type;
    }

    public static async Task<PartyType> GetActiveAsync(IAppDbContext db, Guid tenantId, int id, CancellationToken cancellationToken)
    {
        var type = await OfTenant(db, tenantId).AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
            ?? throw new NotFoundException("نوع طرف قرارداد یافت نشد.");
        type.EnsureActive();
        return type;
    }

    public static async Task<PartyType> GetRequiredByCodeAsync(IAppDbContext db, string code, CancellationToken cancellationToken)
        => await db.PartyTypes.AsNoTracking()
            .FirstOrDefaultAsync(t => t.Code == code, cancellationToken)
            ?? throw new NotFoundException("نوع طرف قرارداد یافت نشد.");

    public static async Task<PartyType> GetRequiredByCodeAsync(IAppDbContext db, Guid tenantId, string code, CancellationToken cancellationToken)
        => await OfTenant(db, tenantId).AsNoTracking()
            .FirstOrDefaultAsync(t => t.Code == code, cancellationToken)
            ?? throw new NotFoundException("نوع طرف قرارداد یافت نشد.");

    public static async Task<IReadOnlyList<PartyType>> GetActiveManyAsync(
        IAppDbContext db,
        IReadOnlyList<int> ids,
        CancellationToken cancellationToken)
    {
        var distinct = ids.Where(id => id > 0).Distinct().ToList();
        if (distinct.Count == 0)
            throw new NotFoundException("نوع طرف قرارداد یافت نشد.");

        var types = await db.PartyTypes.AsNoTracking()
            .Where(t => distinct.Contains(t.Id))
            .ToListAsync(cancellationToken);
        if (types.Count != distinct.Count)
            throw new NotFoundException("نوع طرف قرارداد یافت نشد.");

        foreach (var type in types)
            type.EnsureActive();

        return distinct.Select(id => types.First(t => t.Id == id)).ToList();
    }
}
