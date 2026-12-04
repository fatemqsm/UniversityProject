using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Domain.DomainServices;

public static class ContractExpirationRules
{
    public static ContractExpirationStatus? Resolve(string? effectiveFrom, string? effectiveTo, DateTime utcNow)
    {
        if (!ContractDateRules.TryToGregorianDate(effectiveFrom, out var from)
            || !ContractDateRules.TryToGregorianDate(effectiveTo, out var to))
            return null;

        from = from.Date;
        to = to.Date;
        if (to < from)
            return null;

        var today = utcNow.Date;
        if (today >= to)
            return ContractExpirationStatus.Expired;

        var totalTicks = (to - from).Ticks;
        if (totalTicks <= 0)
            return ContractExpirationStatus.Active;

        var threshold = from.AddTicks(totalTicks * 11L / 12L).Date;
        if (today >= threshold)
            return ContractExpirationStatus.ExpiringSoon;

        return ContractExpirationStatus.Active;
    }
}
