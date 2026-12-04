using ContractPlatform.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Parties;

internal static class PartyContractRole
{
    // Party-type ids are global and a rule's composite FK keeps it in its type's tenant, so no tenant
    // filter is needed (which also lets a platform admin create a party for any tenant).
    public static Task<bool> CanReceiveContractsAsync(
        IAppDbContext db,
        int partyTypeId,
        CancellationToken cancellationToken)
        => db.PartyTypeContractRules.IgnoreQueryFilters().AsNoTracking()
            .AnyAsync(r => r.ToPartyTypeId == partyTypeId, cancellationToken);
}
