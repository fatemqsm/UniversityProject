using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Domain;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Application.Features.Contracts;

internal static class ContractAccess
{
    // Members of either side, or holders of Contracts.ViewAll.
    public static void EnsureCanView(ICurrentUser user, Contract contract)
        => user.EnsureCanView(PermissionCatalog.ContractsViewAll, contract.RequesterPartyId, contract.TargetPartyId);

    // Acting on a contract (comment, attach, pay, ...) is for its parties only.
    public static void EnsureMember(ICurrentUser user, Contract contract)
        => user.EnsureMemberOfAny(contract.RequesterPartyId, contract.TargetPartyId);

    // The text is sensitive: a non-party needs Contracts.ViewContent, ViewAll alone is not enough.
    public static bool CanViewBody(ICurrentUser user, Contract contract)
        => user.BelongsToAny(contract.RequesterPartyId, contract.TargetPartyId)
           || user.Has(PermissionCatalog.ContractsViewContent);

    public static bool CanEditBody(ICurrentUser user, Contract contract)
        => contract.Status is ContractStatus.DraftGenerated or ContractStatus.Negotiation
           && user.BelongsTo(contract.ContentEditorPartyId)
           && user.Has(PermissionCatalog.ContractsNegotiate);
}
