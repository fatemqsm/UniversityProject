using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Domain.DomainServices;

public static class ContractPaymentStatusMachine
{
    private static readonly Dictionary<ContractPaymentStatus, ContractPaymentStatus[]> Allowed = new()
    {
        [ContractPaymentStatus.InvoiceSent] =
            [ContractPaymentStatus.Paid, ContractPaymentStatus.Failed, ContractPaymentStatus.Rejected],
        [ContractPaymentStatus.Paid] = [ContractPaymentStatus.SettledToPayee, ContractPaymentStatus.Failed],
        [ContractPaymentStatus.SettledToPayee] = [],
        [ContractPaymentStatus.Failed] = [],
        [ContractPaymentStatus.Rejected] = []
    };

    public static void EnsureCanTransition(ContractPaymentStatus from, ContractPaymentStatus to)
    {
        if (from == to)
            return;

        if (Allowed.TryGetValue(from, out var next) && next.Contains(to))
            return;

        throw new DomainException(
            "payment.invalid.transition",
            $"گذار وضعیت پرداخت از {from} به {to} مجاز نیست.");
    }
}
