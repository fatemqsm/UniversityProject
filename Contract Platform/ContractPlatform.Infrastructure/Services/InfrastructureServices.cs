using System.Text.Json;
using ContractPlatform.Application.Abstractions;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;
using ContractPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Infrastructure.Services;

public sealed class ContractNumberGenerator(ContractPlatformDbContext db) : IContractNumberGenerator
{
    public async Task<string> NextAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var year = DateTime.UtcNow.Year;
        var count = await db.Contracts.IgnoreQueryFilters()
            .CountAsync(c => c.RequesterParty.TenantId == tenantId && c.CreatedAt.Year == year, cancellationToken);
        return $"CP-{year}-{(count + 1):D5}";
    }
}

public sealed class AuditLogger(ContractPlatformDbContext db, ICurrentUser user) : IAuditLogger
{
    public async Task WriteAsync(
        AuditAction action,
        AuditEntityType entityType,
        Guid? entityId,
        Guid? contractId = null,
        int? versionNumber = null,
        Enum? previousStatus = null,
        Enum? newStatus = null,
        object? data = null,
        CancellationToken cancellationToken = default)
    {
        var log = AuditLog.Create(
            user.TenantId,
            user.UserId,
            action,
            entityType,
            entityId,
            contractId,
            versionNumber,
            previousStatus,
            newStatus,
            data is null ? null : JsonSerializer.Serialize(data),
            user.IpAddress);
        db.AuditLogs.Add(log);
        await db.SaveChangesAsync(cancellationToken);
    }
}

public sealed class IdempotencyStore(ContractPlatformDbContext db) : IIdempotencyStore
{
    public async Task<string?> GetAsync(Guid tenantId, string key, CancellationToken cancellationToken)
        => await db.IdempotencyRecords
            .Where(x => x.TenantId == tenantId && x.Key == key)
            .Select(x => x.ResponseJson)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task SaveAsync(Guid tenantId, string key, string responseJson, CancellationToken cancellationToken)
    {
        db.IdempotencyRecords.Add(IdempotencyRecord.Create(tenantId, key, responseJson));
        await db.SaveChangesAsync(cancellationToken);
    }
}
