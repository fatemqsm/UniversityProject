namespace ContractPlatform.Domain.Common;

// Base of every table-backed type. TKey is Guid (via Entity) except the int-identity lookups.
public abstract class Entity<TKey> where TKey : struct, IEquatable<TKey>
{
    public TKey Id { get; protected set; }
    public DateTime CreatedAt { get; protected set; }
    public DateTime? UpdatedAt { get; protected set; }

    // Unsaved int-identity rows all have Id 0, so a default Id only equals the same instance.
    public override bool Equals(object? obj)
        => ReferenceEquals(this, obj)
            || (obj is Entity<TKey> other
                && other.GetType() == GetType()
                && !Id.Equals(default)
                && other.Id.Equals(Id));

    public override int GetHashCode() => Id.GetHashCode();
}

public abstract class Entity : Entity<Guid>;

public abstract class AggregateRoot : Entity
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void Raise(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    public void ClearDomainEvents() => _domainEvents.Clear();
}
