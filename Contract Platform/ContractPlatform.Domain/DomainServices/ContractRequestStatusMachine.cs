using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Domain.DomainServices;

public static class ContractRequestStatusMachine
{
    private static readonly Dictionary<ContractRequestStatus, ContractRequestStatus[]> Allowed = new()
    {
        [ContractRequestStatus.Draft] =
        [
            ContractRequestStatus.Submitted
        ],
        [ContractRequestStatus.Submitted] =
        [
            ContractRequestStatus.UnderReview,
            ContractRequestStatus.Approved,
            ContractRequestStatus.Rejected,
            ContractRequestStatus.Cancelled,
            ContractRequestStatus.AwaitingRequesterInfo
        ],
        [ContractRequestStatus.UnderReview] =
        [
            ContractRequestStatus.Approved,
            ContractRequestStatus.Rejected,
            ContractRequestStatus.Cancelled,
            ContractRequestStatus.AwaitingRequesterInfo
        ],
        [ContractRequestStatus.AwaitingRequesterInfo] =
        [
            ContractRequestStatus.UnderReview,
            ContractRequestStatus.Rejected,
            ContractRequestStatus.Cancelled
        ],
    };

    public static void EnsureCanTransition(ContractRequestStatus from, ContractRequestStatus to)
    {
        if (Allowed.TryGetValue(from, out var next) && next.Contains(to))
            return;

        throw new DomainException(
            "request.invalid.transition",
            $"گذار وضعیت درخواست از {from} به {to} مجاز نیست.");
    }
}
