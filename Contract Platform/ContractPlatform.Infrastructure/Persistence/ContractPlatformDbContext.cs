using System.Text.Json;
using ContractPlatform.Application.Abstractions;
using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace ContractPlatform.Infrastructure.Persistence;

public sealed class ContractPlatformDbContext(DbContextOptions<ContractPlatformDbContext> options, ICurrentUser currentUser)
    : DbContext(options), IAppDbContext
{
    public Guid CurrentTenantId => currentUser.IsAuthenticated ? currentUser.TenantId : Guid.Empty;

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Party> Parties => Set<Party>();
    public DbSet<PartyType> PartyTypes => Set<PartyType>();
    public DbSet<PartyTypeContractRule> PartyTypeContractRules => Set<PartyTypeContractRule>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserPermission> UserPermissions => Set<UserPermission>();
    public DbSet<User> Users => Set<User>();
    public DbSet<ContractRequest> ContractRequests => Set<ContractRequest>();
    public DbSet<ContractTemplate> ContractTemplates => Set<ContractTemplate>();
    public DbSet<ContractTemplatePartyType> ContractTemplatePartyTypes => Set<ContractTemplatePartyType>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<ContractVersion> ContractVersions => Set<ContractVersion>();
    public DbSet<Signature> Signatures => Set<Signature>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ContractTemplateVersion> ContractTemplateVersions => Set<ContractTemplateVersion>();
    public DbSet<ContractTemplateStep> ContractTemplateSteps => Set<ContractTemplateStep>();
    public DbSet<ContractTemplateField> ContractTemplateFields => Set<ContractTemplateField>();
    public DbSet<ContractRequestFieldValue> ContractRequestFieldValues => Set<ContractRequestFieldValue>();
    public DbSet<ContractRequestComment> ContractRequestComments => Set<ContractRequestComment>();
    public DbSet<ContractRequestAttachment> ContractRequestAttachments => Set<ContractRequestAttachment>();
    public DbSet<ContractPayment> ContractPayments => Set<ContractPayment>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();

    IQueryable<Tenant> IAppDbContext.Tenants => Tenants;
    IQueryable<Party> IAppDbContext.Parties => Parties;
    IQueryable<PartyType> IAppDbContext.PartyTypes => PartyTypes;
    IQueryable<PartyTypeContractRule> IAppDbContext.PartyTypeContractRules => PartyTypeContractRules;
    IQueryable<Permission> IAppDbContext.Permissions => Permissions;
    IQueryable<UserPermission> IAppDbContext.UserPermissions => UserPermissions;
    IQueryable<User> IAppDbContext.Users => Users;
    IQueryable<ContractRequest> IAppDbContext.ContractRequests => ContractRequests;
    IQueryable<ContractTemplate> IAppDbContext.ContractTemplates => ContractTemplates;
    IQueryable<Contract> IAppDbContext.Contracts => Contracts;
    IQueryable<ContractVersion> IAppDbContext.ContractVersions => ContractVersions;
    IQueryable<Signature> IAppDbContext.Signatures => Signatures;
    IQueryable<Document> IAppDbContext.Documents => Documents;
    IQueryable<AuditLog> IAppDbContext.AuditLogs => AuditLogs;
    IQueryable<ContractTemplateVersion> IAppDbContext.ContractTemplateVersions => ContractTemplateVersions;
    IQueryable<ContractTemplateStep> IAppDbContext.ContractTemplateSteps => ContractTemplateSteps;
    IQueryable<ContractTemplateField> IAppDbContext.ContractTemplateFields => ContractTemplateFields;
    IQueryable<ContractRequestFieldValue> IAppDbContext.ContractRequestFieldValues => ContractRequestFieldValues;
    IQueryable<ContractRequestComment> IAppDbContext.ContractRequestComments => ContractRequestComments;
    IQueryable<ContractRequestAttachment> IAppDbContext.ContractRequestAttachments => ContractRequestAttachments;
    IQueryable<ContractPayment> IAppDbContext.ContractPayments => ContractPayments;

    void IAppDbContext.Add<T>(T entity) => Set<T>().Add(entity);
    void IAppDbContext.Remove<T>(T entity) => Set<T>().Remove(entity);
    void IAppDbContext.ClearChangeTracker() => ChangeTracker.Clear();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ConfigureDomain();

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var id = entityType.FindProperty("Id");
            if (id?.ClrType == typeof(Guid))
                id.ValueGenerated = Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.Never;

            if (typeof(AggregateRoot).IsAssignableFrom(entityType.ClrType))
                modelBuilder.Entity(entityType.ClrType).Ignore(nameof(AggregateRoot.DomainEvents));
        }
        modelBuilder.Entity<PartyType>().HasQueryFilter(x => x.TenantId == CurrentTenantId);
        modelBuilder.Entity<PartyTypeContractRule>().HasQueryFilter(x => x.TenantId == CurrentTenantId);
        // A platform user has no party, so it is only reachable with IgnoreQueryFilters.
        modelBuilder.Entity<User>().HasQueryFilter(x => x.Party!.TenantId == CurrentTenantId);
        modelBuilder.Entity<UserPermission>().HasQueryFilter(x => x.User.Party!.TenantId == CurrentTenantId);
        modelBuilder.Entity<Party>().HasQueryFilter(x => x.TenantId == CurrentTenantId);
        modelBuilder.Entity<ContractTemplate>().HasQueryFilter(x => x.OwnerParty.TenantId == CurrentTenantId);
        modelBuilder.Entity<ContractTemplatePartyType>().HasQueryFilter(x => x.Template.OwnerParty.TenantId == CurrentTenantId);
        modelBuilder.Entity<ContractTemplateVersion>().HasQueryFilter(x => x.Template.OwnerParty.TenantId == CurrentTenantId);
        modelBuilder.Entity<ContractTemplateStep>().HasQueryFilter(x => x.TemplateVersion.Template.OwnerParty.TenantId == CurrentTenantId);
        modelBuilder.Entity<ContractTemplateField>().HasQueryFilter(x => x.TemplateVersion.Template.OwnerParty.TenantId == CurrentTenantId);
        modelBuilder.Entity<ContractRequest>().HasQueryFilter(x => x.RequesterParty.TenantId == CurrentTenantId);
        modelBuilder.Entity<ContractRequestFieldValue>().HasQueryFilter(x => x.ContractRequest.RequesterParty.TenantId == CurrentTenantId);
        modelBuilder.Entity<ContractRequestComment>().HasQueryFilter(x => x.ContractRequest.RequesterParty.TenantId == CurrentTenantId);
        modelBuilder.Entity<ContractRequestAttachment>().HasQueryFilter(x => x.ContractRequest.RequesterParty.TenantId == CurrentTenantId);
        modelBuilder.Entity<Contract>().HasQueryFilter(x => x.RequesterParty.TenantId == CurrentTenantId);
        modelBuilder.Entity<ContractPayment>().HasQueryFilter(x => x.Contract.RequesterParty.TenantId == CurrentTenantId);
        modelBuilder.Entity<ContractVersion>().HasQueryFilter(x => x.Contract.RequesterParty.TenantId == CurrentTenantId);
        modelBuilder.Entity<Signature>().HasQueryFilter(x => x.Contract.RequesterParty.TenantId == CurrentTenantId);
        modelBuilder.Entity<Document>().HasQueryFilter(x => x.Contract.RequesterParty.TenantId == CurrentTenantId);
        modelBuilder.Entity<AuditLog>().HasQueryFilter(x => x.TenantId == CurrentTenantId);
    }

    public async Task AddTemplateGraphAsync(ContractTemplate template, CancellationToken cancellationToken = default)
    {
        var draftId = template.CurrentDraftVersionId;
        var publishedId = template.CurrentPublishedVersionId;
        ContractTemplates.Add(template);

        var entry = Entry(template);
        entry.Property(x => x.CurrentDraftVersionId).CurrentValue = null;
        entry.Property(x => x.CurrentPublishedVersionId).CurrentValue = null;

        var startedTransaction = Database.CurrentTransaction is null;
        IDbContextTransaction? transaction = startedTransaction
            ? await Database.BeginTransactionAsync(cancellationToken)
            : null;
        try
        {
            await SaveChangesAsync(cancellationToken);
            entry.Property(x => x.CurrentDraftVersionId).CurrentValue = draftId;
            entry.Property(x => x.CurrentPublishedVersionId).CurrentValue = publishedId;
            await SaveChangesAsync(cancellationToken);
            if (transaction is not null)
                await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            if (transaction is not null)
                await transaction.RollbackAsync(cancellationToken);
            throw;
        }
        finally
        {
            if (transaction is not null)
                await transaction.DisposeAsync();
        }
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var aggregates = ChangeTracker
            .Entries<AggregateRoot>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Count > 0)
            .ToList();

        foreach (var aggregate in aggregates)
        {
            var tenantId = currentUser.IsAuthenticated
                ? currentUser.TenantId
                : throw new InvalidOperationException($"Cannot write outbox for '{aggregate.GetType().Name}' without an authenticated tenant.");
            foreach (var domainEvent in aggregate.DomainEvents)
            {
                OutboxMessages.Add(OutboxMessage.From(
                    tenantId,
                    domainEvent.GetType().Name,
                    JsonSerializer.Serialize(domainEvent, domainEvent.GetType()),
                    domainEvent.OccurredAt));
            }

            aggregate.ClearDomainEvents();
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
