using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Domain.DomainServices;

public static class ContractStatusMachine
{
    private static readonly Dictionary<ContractStatus, ContractStatus[]> Allowed = new()
    {
        [ContractStatus.DraftGenerated] = [ContractStatus.Negotiation, ContractStatus.Cancelled],
        [ContractStatus.Negotiation] = [ContractStatus.Final, ContractStatus.Cancelled],
        [ContractStatus.Final] = [ContractStatus.PendingInvoice, ContractStatus.PendingSignature, ContractStatus.Negotiation, ContractStatus.Cancelled],
        [ContractStatus.PendingInvoice] = [ContractStatus.PendingPayment, ContractStatus.Cancelled],
        [ContractStatus.PendingPayment] = [ContractStatus.PendingSignature, ContractStatus.Cancelled],
        [ContractStatus.PendingSignature] = [ContractStatus.PartiallySigned, ContractStatus.Signed, ContractStatus.Cancelled],
        [ContractStatus.PartiallySigned] = [ContractStatus.Signed, ContractStatus.Cancelled],
        [ContractStatus.Signed] = [ContractStatus.Active],
        [ContractStatus.Active] = [ContractStatus.Expired, ContractStatus.Terminated],
    };

    public static void EnsureCanTransition(ContractStatus from, ContractStatus to)
    {
        if (from == to)
            return;

        if (Allowed.TryGetValue(from, out var next) && next.Contains(to))
            return;

        throw new DomainException(
            "contract.invalid.transition",
            $"گذار وضعیت قرارداد از {from} به {to} مجاز نیست.");
    }
}
