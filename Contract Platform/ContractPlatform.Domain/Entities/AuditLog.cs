using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Domain.Entities;

public sealed class AuditLog : Entity
{
    public Guid TenantId { get; private set; }
    public Tenant Tenant { get; private set; } = null!;
    public Guid? UserId { get; private set; }
    public User? User { get; private set; }
    public AuditAction Action { get; private set; }
    public AuditEntityType EntityType { get; private set; }
    public Guid? EntityId { get; private set; }
    public Guid? ContractId { get; private set; }
    public Contract? Contract { get; private set; }
    public int? VersionNumber { get; private set; }
    // Enum member name; statuses come from different enums (request, contract, payment).
    public string? PreviousStatus { get; private set; }
    public string? NewStatus { get; private set; }
    public string? DataJson { get; private set; }
    public string? IpAddress { get; private set; }

    private AuditLog() { }

    public static AuditLog Create(
        Guid tenantId,
        Guid? userId,
        AuditAction action,
        AuditEntityType entityType,
        Guid? entityId,
        Guid? contractId = null,
        int? versionNumber = null,
        Enum? previousStatus = null,
        Enum? newStatus = null,
        string? dataJson = null,
        string? ipAddress = null)
    {
        return new AuditLog
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            UserId = userId,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            ContractId = contractId,
            VersionNumber = versionNumber,
            PreviousStatus = previousStatus?.ToString(),
            NewStatus = newStatus?.ToString(),
            DataJson = dataJson,
            IpAddress = ipAddress,
            CreatedAt = DateTime.UtcNow
        };
    }
}
