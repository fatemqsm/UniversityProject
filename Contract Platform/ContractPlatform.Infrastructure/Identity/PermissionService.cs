using System.Text.Json;
using ContractPlatform.Application.Abstractions;
using ContractPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace ContractPlatform.Infrastructure.Identity;

// The database is authoritative; Redis only caches snapshots. A per-user version counter
// (incremented after each committed change) makes old entries unreachable, so a change applies on the
// next request. Any Redis failure falls back to the database and never grants access by itself.
public sealed class PermissionService(
    ContractPlatformDbContext db,
    IConnectionMultiplexer redis,
    ILogger<PermissionService> logger) : IPermissionService
{
    private static readonly TimeSpan EntryTtl = TimeSpan.FromMinutes(5);

    public async Task<PermissionSnapshot> GetAuthoritativeAsync(Guid userId, CancellationToken cancellationToken)
    {
        var row = await db.Users.IgnoreQueryFilters().AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new
            {
                u.IsActive,
                u.PartyId,
                u.PermissionsVersion,
                TenantId = u.Party == null ? (Guid?)null : u.Party.TenantId,
                PartyActive = u.Party == null || u.Party.IsActive,
                TenantActive = u.Party == null || u.Party.Tenant.IsActive,
                Codes = u.Permissions.Select(p => p.Permission.Code).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);
        if (row is null)
            return new PermissionSnapshot(userId, false, null, null, 0, []);

        return new PermissionSnapshot(
            userId,
            row.IsActive && row.PartyActive && row.TenantActive,
            row.TenantId,
            row.PartyId,
            row.PermissionsVersion,
            row.Codes);
    }

    public async Task InvalidateAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        if (userIds.Count == 0)
            return;
        try
        {
            var redisDb = redis.GetDatabase();
            await Task.WhenAll(userIds.Distinct().Select(id => redisDb.StringIncrementAsync(VersionKey(id))));
        }
        catch (Exception ex) when (IsCacheFailure(ex))
        {
            // Entries expire within EntryTtl; security-sensitive checks read the database directly.
            logger.LogWarning(ex, "Permission cache invalidation failed for {Count} user(s).", userIds.Count);
        }
    }

    public async Task<PermissionSnapshot> GetCachedAsync(Guid userId, CancellationToken cancellationToken)
    {
        string? entryKey = null;
        try
        {
            var redisDb = redis.GetDatabase();
            var version = (long?)await redisDb.StringGetAsync(VersionKey(userId)) ?? 0;
            entryKey = EntryKey(userId, version);
            var cached = await redisDb.StringGetAsync(entryKey);
            if (cached.HasValue && JsonSerializer.Deserialize<PermissionSnapshot>(cached.ToString()) is { } hit)
                return hit;
        }
        catch (Exception ex) when (IsCacheFailure(ex))
        {
            logger.LogWarning(ex, "Permission cache read failed; using the database.");
            entryKey = null;
        }

        // Loaded after reading the version: a change committed meanwhile bumps the version,
        // so this entry is written under a key nobody reads any more.
        var snapshot = await GetAuthoritativeAsync(userId, cancellationToken);
        if (entryKey is null)
            return snapshot;

        try
        {
            await redis.GetDatabase().StringSetAsync(entryKey, JsonSerializer.Serialize(snapshot), EntryTtl);
        }
        catch (Exception ex) when (IsCacheFailure(ex))
        {
            logger.LogWarning(ex, "Permission cache write failed.");
        }

        return snapshot;
    }

    private static bool IsCacheFailure(Exception ex)
        => ex is RedisException or TimeoutException or JsonException;

    private static string VersionKey(Guid userId) => $"ContractPlatformPerm:ver:{userId}";

    private static string EntryKey(Guid userId, long version) => $"ContractPlatformPerm:{userId}:{version}";
}
