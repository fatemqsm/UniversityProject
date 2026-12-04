using ContractPlatform.Application.Abstractions;

namespace ContractPlatform.Application.Common;

public static class PermissionAccess
{
    // Tenant scope of an administrative operation: a holder of the System.* permission works in any
    // tenant; everyone else (who passed the Tenant permission in RequestPermissions) only in its own.
    public static void EnsureTenantScope(this ICurrentUser user, Guid tenantId, string systemPermission)
    {
        if (user.Has(systemPermission))
            return;
        if (tenantId == Guid.Empty || tenantId != user.TenantId)
            throw new ForbiddenException("فقط موارد سازمان خودتان را می‌توانید مدیریت کنید.");
    }
}
