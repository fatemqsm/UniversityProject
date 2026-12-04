using ContractPlatform.Domain.Common;

namespace ContractPlatform.Domain.DomainEvents;

public sealed record ContractRequestCreated(
    Guid ContractRequestId,
    Guid RequesterPartyId,
    Guid TargetPartyId) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

public sealed record ContractRequestReviewed(Guid ContractRequestId) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

public sealed record ContractRequestApproved(Guid ContractRequestId) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

public sealed record ContractRequestRejected(Guid ContractRequestId, string Reason) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

public sealed record ContractRequestCancelled(Guid ContractRequestId, string? Reason) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

public sealed record ContractCreated(Guid ContractId, string ContractNumber) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

public sealed record ContractVersionCreated(Guid ContractId, Guid VersionId, int VersionNumber) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

public sealed record ContractSubmitted(Guid ContractId) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

public sealed record ContractSigned(Guid ContractId, Guid PartyId, Guid UserId) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

public sealed record ContractActivated(Guid ContractId, string ContractNumber) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

public sealed record ContractStatusChanged(
    Guid ContractId,
    Enums.ContractStatus PreviousStatus,
    Enums.ContractStatus NewStatus) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

public sealed record ContractPaymentIssued(Guid PaymentId, Guid ContractId, int AmountRial) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

public sealed record ContractPaymentPaid(
    Guid PaymentId,
    Guid ContractId,
    int AmountRial,
    string BaleChargeId) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

public sealed record ContractPaymentSettled(
    Guid PaymentId,
    Guid ContractId,
    Guid PayeePartyId,
    int AmountRial) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}
