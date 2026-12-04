using ContractPlatform.Domain.Entities;

namespace ContractPlatform.Application.Abstractions;

public interface IContractRequestRepository
{
    Task<ContractRequest?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken);
    void Add(ContractRequest request);
}

public interface IContractRepository
{
    Task<Contract?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken);
    void Add(Contract contract);
}

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);
    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken);
    Task<User?> GetByIdIgnoreFiltersAsync(Guid id, CancellationToken cancellationToken);
}

public interface IPartyRepository
{
    Task<Party?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken);
    Task<Party?> GetByNationalIdAsync(Guid tenantId, string nationalId, CancellationToken cancellationToken);
}

public interface ITemplateRepository
{
    Task<ContractTemplate?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken);
    Task<ContractTemplate?> GetDefinitionAsync(Guid tenantId, Guid id, CancellationToken cancellationToken);
    Task AddAndSaveAsync(ContractTemplate template, CancellationToken cancellationToken);
    Task ClearDraftChildrenAsync(Guid tenantId, Guid templateVersionId, CancellationToken cancellationToken);
}

public interface ITemplateVersionRepository
{
    Task<ContractTemplateVersion?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken);
}

public interface IContractPaymentRepository
{
    Task<ContractPayment?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken);
    Task<ContractPayment?> GetOpenByContractIdAsync(Guid tenantId, Guid contractId, CancellationToken cancellationToken);
    Task<ContractPayment?> GetLatestByContractIdAsync(Guid tenantId, Guid contractId, CancellationToken cancellationToken);
    Task<ContractPayment?> GetByInvoicePayloadIgnoreFiltersAsync(string invoicePayload, CancellationToken cancellationToken);
    void Add(ContractPayment payment);
}
