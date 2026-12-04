using ContractPlatform.Domain.Common;

namespace ContractPlatform.Infrastructure.Persistence;

public sealed class OutboxMessage : Entity
{
    public Guid TenantId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    // When the domain event happened; CreatedAt is when the row was written.
    public DateTime OccurredAt { get; set; }
    public DateTime? ProcessedAt { get; set; }

    public static OutboxMessage From(Guid tenantId, string eventType, string payload, DateTime occurredAt)
        => new()
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            EventType = eventType,
            Payload = payload,
            OccurredAt = occurredAt,
            CreatedAt = DateTime.UtcNow
        };
}

public sealed class IdempotencyRecord : Entity
{
    public Guid TenantId { get; set; }
    public string Key { get; set; } = string.Empty;
    public string ResponseJson { get; set; } = string.Empty;

    public static IdempotencyRecord Create(Guid tenantId, string key, string responseJson)
        => new()
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Key = key,
            ResponseJson = responseJson,
            CreatedAt = DateTime.UtcNow
        };
}
