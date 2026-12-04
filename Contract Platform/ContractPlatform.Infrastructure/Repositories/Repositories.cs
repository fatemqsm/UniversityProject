using ContractPlatform.Application.Abstractions;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;
using ContractPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Infrastructure.Repositories;

public sealed class ContractRequestRepository(ContractPlatformDbContext db) : IContractRequestRepository
{
    public Task<ContractRequest?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken)
        => db.ContractRequests
            .Include(x => x.PartyTypeContractRule)
            .Include(x => x.FieldValues)
            .Include(x => x.Comments)
            // RemoveAttachment checks the uploader's party.
            .Include(x => x.Attachments)
                .ThenInclude(a => a.UploadedByUser)
            .FirstOrDefaultAsync(x => x.Id == id && x.RequesterParty.TenantId == tenantId, cancellationToken);


    public void Add(ContractRequest request) => db.ContractRequests.Add(request);
}

public sealed class ContractRepository(ContractPlatformDbContext db) : IContractRepository
{
    public Task<Contract?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken)
        => db.Contracts
            .Include(x => x.Versions)
            .Include(x => x.Signatures)
            .Include(x => x.Documents)
            .FirstOrDefaultAsync(x => x.Id == id && x.RequesterParty.TenantId == tenantId, cancellationToken);

    public void Add(Contract contract) => db.Contracts.Add(contract);
}

public sealed class UserRepository(ContractPlatformDbContext db) : IUserRepository
{
    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        => WithLoginIncludes()
            .FirstOrDefaultAsync(x => x.Email == email.Trim().ToLowerInvariant(), cancellationToken);

    public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
        => WithLoginIncludes()
            .FirstOrDefaultAsync(x => x.Username == username.Trim().ToLowerInvariant(), cancellationToken);

    public Task<User?> GetByIdIgnoreFiltersAsync(Guid id, CancellationToken cancellationToken)
        => WithLoginIncludes()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    private IQueryable<User> WithLoginIncludes()
        => db.Users.IgnoreQueryFilters()
            .Include(x => x.Party)
                .ThenInclude(x => x!.PartyType)
            .Include(x => x.Party)
                .ThenInclude(x => x!.Tenant)
            .Include(x => x.Permissions)
                .ThenInclude(x => x.Permission);
}

public sealed class PartyRepository(ContractPlatformDbContext db) : IPartyRepository
{
    // Loads the party's earliest user for its contact e-mail (contract templates, party DTOs).
    public Task<Party?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken)
        => db.Parties
            .Include(x => x.PartyType)
            .Include(x => x.Users.OrderBy(u => u.CreatedAt).Take(1))
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantId, cancellationToken);

    public Task<Party?> GetByNationalIdAsync(Guid tenantId, string nationalId, CancellationToken cancellationToken)
        => db.Parties.IgnoreQueryFilters()
            .Include(x => x.PartyType)
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.NationalId == nationalId.Trim(), cancellationToken);
}

public sealed class TemplateRepository(ContractPlatformDbContext db) : ITemplateRepository
{
    public Task<ContractTemplate?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken)
        => db.ContractTemplates
            .Include(x => x.PartyType)
            .FirstOrDefaultAsync(x => x.Id == id && x.OwnerParty.TenantId == tenantId, cancellationToken);

    public Task<ContractTemplate?> GetDefinitionAsync(Guid tenantId, Guid id, CancellationToken cancellationToken)
        => db.ContractTemplates
            .Include(x => x.PartyType)
            .Include(x => x.ApplicablePartyTypes)
                .ThenInclude(x => x.PartyType)
            .Include(x => x.Versions)
                .ThenInclude(v => v.Steps)
            .Include(x => x.Versions)
                .ThenInclude(v => v.Fields)
            .FirstOrDefaultAsync(x => x.Id == id && x.OwnerParty.TenantId == tenantId, cancellationToken);

    public Task AddAndSaveAsync(ContractTemplate template, CancellationToken cancellationToken)
        => db.AddTemplateGraphAsync(template, cancellationToken);

    public async Task ClearDraftChildrenAsync(Guid tenantId, Guid templateVersionId, CancellationToken cancellationToken)
    {
        await db.ContractTemplateFields
            .Where(x => x.TemplateVersionId == templateVersionId && x.TemplateVersion.Template.OwnerParty.TenantId == tenantId)
            .ExecuteDeleteAsync(cancellationToken);
        await db.ContractTemplateSteps
            .Where(x => x.TemplateVersionId == templateVersionId && x.TemplateVersion.Template.OwnerParty.TenantId == tenantId)
            .ExecuteDeleteAsync(cancellationToken);
    }
}

public sealed class TemplateVersionRepository(ContractPlatformDbContext db) : ITemplateVersionRepository
{
    public Task<ContractTemplateVersion?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken)
        => db.ContractTemplateVersions
            .Include(x => x.Steps)
            .Include(x => x.Fields)
            .FirstOrDefaultAsync(x => x.Template.OwnerParty.TenantId == tenantId && x.Id == id, cancellationToken);
}

public sealed class ContractPaymentRepository(ContractPlatformDbContext db) : IContractPaymentRepository
{
    public Task<ContractPayment?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken)
        => Query(tenantId).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<ContractPayment?> GetOpenByContractIdAsync(Guid tenantId, Guid contractId, CancellationToken cancellationToken)
        => Query(tenantId).FirstOrDefaultAsync(
            x => x.ContractId == contractId &&
                 (x.Status == ContractPaymentStatus.InvoiceSent || x.Status == ContractPaymentStatus.Paid),
            cancellationToken);

    public Task<ContractPayment?> GetLatestByContractIdAsync(Guid tenantId, Guid contractId, CancellationToken cancellationToken)
        => Query(tenantId)
            .Where(x => x.ContractId == contractId)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<ContractPayment?> GetByInvoicePayloadIgnoreFiltersAsync(string invoicePayload, CancellationToken cancellationToken)
        => db.ContractPayments
            .IgnoreQueryFilters()
            .Include(x => x.Contract)
                .ThenInclude(c => c.Versions)
            .Include(x => x.Contract)
                .ThenInclude(c => c.Signatures)
            .Include(x => x.PayerParty)
            .Include(x => x.PayeeParty)
            .FirstOrDefaultAsync(x => x.InvoicePayload == invoicePayload, cancellationToken);

    public void Add(ContractPayment payment) => db.ContractPayments.Add(payment);

    private IQueryable<ContractPayment> Query(Guid tenantId)
        => db.ContractPayments
            .Include(x => x.Contract)
                .ThenInclude(c => c.Versions)
            .Include(x => x.Contract)
                .ThenInclude(c => c.Signatures)
            .Where(x => x.Contract.RequesterParty.TenantId == tenantId);
}
