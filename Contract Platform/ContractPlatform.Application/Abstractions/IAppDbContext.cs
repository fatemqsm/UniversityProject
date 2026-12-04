using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Abstractions;

public interface IAppDbContext
{
    IQueryable<Domain.Entities.Tenant> Tenants { get; }
    IQueryable<Domain.Entities.Party> Parties { get; }
    IQueryable<Domain.Entities.PartyType> PartyTypes { get; }
    IQueryable<Domain.Entities.PartyTypeContractRule> PartyTypeContractRules { get; }
    IQueryable<Domain.Entities.Permission> Permissions { get; }
    IQueryable<Domain.Entities.UserPermission> UserPermissions { get; }
    IQueryable<Domain.Entities.User> Users { get; }
    IQueryable<Domain.Entities.ContractRequest> ContractRequests { get; }
    IQueryable<Domain.Entities.ContractTemplate> ContractTemplates { get; }
    IQueryable<Domain.Entities.Contract> Contracts { get; }
    IQueryable<Domain.Entities.ContractVersion> ContractVersions { get; }
    IQueryable<Domain.Entities.Signature> Signatures { get; }
    IQueryable<Domain.Entities.Document> Documents { get; }
    IQueryable<Domain.Entities.AuditLog> AuditLogs { get; }
    IQueryable<Domain.Entities.ContractTemplateVersion> ContractTemplateVersions { get; }
    IQueryable<Domain.Entities.ContractTemplateStep> ContractTemplateSteps { get; }
    IQueryable<Domain.Entities.ContractTemplateField> ContractTemplateFields { get; }
    IQueryable<Domain.Entities.ContractRequestFieldValue> ContractRequestFieldValues { get; }
    IQueryable<Domain.Entities.ContractRequestComment> ContractRequestComments { get; }
    IQueryable<Domain.Entities.ContractRequestAttachment> ContractRequestAttachments { get; }
    IQueryable<Domain.Entities.ContractPayment> ContractPayments { get; }

    void Add<T>(T entity) where T : class;
    void Remove<T>(T entity) where T : class;
    void ClearChangeTracker();
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
