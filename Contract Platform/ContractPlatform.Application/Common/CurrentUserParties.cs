using ContractPlatform.Application.Abstractions;

namespace ContractPlatform.Application.Common;

// Record-level checks. Acting on a record (submit, sign, pay, ...) always needs membership of the
// party; a *.ViewAll permission only widens what may be viewed.
public static class CurrentUserParties
{
    public static bool HasParty(this ICurrentUser user)
        => user.PartyId is not null;

    public static bool BelongsTo(this ICurrentUser user, Guid partyId)
        => user.PartyId == partyId;

    public static bool BelongsToAny(this ICurrentUser user, Guid partyA, Guid partyB)
        => user.BelongsTo(partyA) || user.BelongsTo(partyB);

    // View access to a record of parties A and B: a member of either, or a holder of viewAllPermission.
    public static bool CanView(this ICurrentUser user, string viewAllPermission, Guid partyA, Guid partyB)
        => user.Has(viewAllPermission) || user.BelongsToAny(partyA, partyB);

    public static void EnsureCanView(this ICurrentUser user, string viewAllPermission, Guid partyA, Guid partyB)
    {
        if (!user.CanView(viewAllPermission, partyA, partyB))
            throw new ForbiddenException("به این مورد دسترسی ندارید.");
    }

    public static void EnsureMemberOfAny(this ICurrentUser user, Guid partyA, Guid partyB)
    {
        if (!user.BelongsToAny(partyA, partyB))
            throw new ForbiddenException("فقط کاربران طرف‌های قرارداد می‌توانند این اقدام را انجام دهند.");
    }

    public static Guid RequireActingParty(this ICurrentUser user)
        => user.PartyId ?? throw new ForbiddenException("کاربر به طرف قراردادی متصل نیست.");

    public static Guid RequireActingPartyOn(this ICurrentUser user, params Guid[] candidates)
    {
        foreach (var id in candidates)
        {
            if (user.BelongsTo(id))
                return id;
        }

        throw new ForbiddenException("فقط کاربران طرف‌های قرارداد می‌توانند این اقدام را انجام دهند.");
    }

    // Only a user of the party may act for it.
    public static Guid RequireMemberOf(this ICurrentUser user, Guid partyId)
    {
        if (user.BelongsTo(partyId))
            return partyId;
        throw new ForbiddenException("فقط کاربران همین طرف قرارداد می‌توانند این اقدام را انجام دهند.");
    }
}
