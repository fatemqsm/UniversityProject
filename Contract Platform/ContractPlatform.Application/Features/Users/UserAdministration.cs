using System.Text.Json;
using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Domain;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Users;

// Delegation rules for creating users and changing their access. The actor's permissions always come
// from the database (never the cache or the request), so a just-revoked permission cannot be delegated.
internal static class UserAdministration
{
    public static async Task<IReadOnlyCollection<string>> ActorPermissionsAsync(
        IPermissionService permissions,
        ICurrentUser actor,
        CancellationToken cancellationToken)
    {
        var snapshot = await permissions.GetAuthoritativeAsync(actor.UserId, cancellationToken);
        if (!snapshot.IsActive)
            throw new UnauthorizedAppException("حساب کاربری غیرفعال است.");
        return snapshot.Codes.ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    // The complete set the target ends up with. Every requested code must be a Tenant catalog code.
    // The actor may add or remove only codes it holds (System.Users.Manage may grant any Tenant code);
    // codes it may not manage stay exactly as they are. An add it may not make rejects the whole operation.
    public static IReadOnlyList<string> ResolveGrant(
        IReadOnlyCollection<string> actorCodes,
        IReadOnlyCollection<string> currentCodes,
        IReadOnlyCollection<string> requestedCodes)
    {
        var invalid = requestedCodes
            .Where(c => PermissionCatalog.Find(c) is not { Scope: PermissionScope.Tenant })
            .ToList();
        if (invalid.Count > 0)
            throw new ValidationException(
                "این دسترسی‌ها وجود ندارند یا به کاربر سازمان داده نمی‌شوند: " + string.Join("، ", invalid));

        var root = actorCodes.Contains(PermissionCatalog.SystemUsersManage);
        bool CanManage(string code) => root || actorCodes.Contains(code);

        var requested = requestedCodes.Select(c => PermissionCatalog.Find(c)!.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var current = currentCodes.ToHashSet(StringComparer.OrdinalIgnoreCase);

        var deniedAdds = requested.Where(c => !current.Contains(c) && !CanManage(c)).ToList();
        if (deniedAdds.Count > 0)
            throw new ForbiddenException(
                "این دسترسی‌ها را ندارید و نمی‌توانید به دیگری بدهید: " + string.Join("، ", deniedAdds));

        return requested.Where(CanManage)
            .Concat(current.Where(c => !CanManage(c)))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c, StringComparer.Ordinal)
            .ToList();
    }

    public static void EnsureNotSelf(ICurrentUser actor, User target)
    {
        if (target.Id == actor.UserId)
            throw new ForbiddenException("دسترسی یا وضعیت حساب خودتان را نمی‌توانید تغییر دهید.");
    }

    // Editing or (de)activating a user who holds permissions the actor lacks would let a lesser
    // admin act on a greater one. Permissions must be loaded on the target.
    public static void EnsureNotSuperior(IReadOnlyCollection<string> actorCodes, User target)
    {
        if (actorCodes.Contains(PermissionCatalog.SystemUsersManage))
            return;
        if (target.Permissions.Any(p => !actorCodes.Contains(p.Permission.Code)))
            throw new ForbiddenException("این کاربر دسترسی‌هایی دارد که شما ندارید؛ امکان تغییر آن را ندارید.");
    }

    public static async Task<IReadOnlyList<Permission>> LoadPermissionsAsync(
        IAppDbContext db,
        IReadOnlyCollection<string> codes,
        CancellationToken cancellationToken)
    {
        if (codes.Count == 0)
            return [];
        var permissions = await db.Permissions.Where(p => codes.Contains(p.Code)).ToListAsync(cancellationToken);
        if (permissions.Count != codes.Count)
            throw new InvalidOperationException("Permissions table is out of sync with PermissionCatalog.");
        return permissions;
    }

    // A user tracked with its Party and Permissions (Permission loaded); null for unknown or platform users.
    public static Task<User?> LoadTenantUserAsync(IAppDbContext db, Guid userId, CancellationToken cancellationToken)
        => db.Users.IgnoreQueryFilters()
            .Include(x => x.Party)
            .Include(x => x.Permissions)
                .ThenInclude(x => x.Permission)
            .FirstOrDefaultAsync(x => x.Id == userId && x.PartyId != null, cancellationToken);

    // Added to the same save as the change it records; the row belongs to the target's tenant.
    public static void Audit(
        IAppDbContext db,
        ICurrentUser actor,
        Guid tenantId,
        AuditAction action,
        Guid userId,
        object? data = null)
        => db.Add(AuditLog.Create(
            tenantId,
            actor.UserId,
            action,
            AuditEntityType.User,
            userId,
            dataJson: data is null ? null : JsonSerializer.Serialize(data),
            ipAddress: actor.IpAddress));
}
