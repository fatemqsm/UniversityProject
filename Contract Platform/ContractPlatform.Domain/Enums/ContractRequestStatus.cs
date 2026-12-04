namespace ContractPlatform.Domain.Enums;

public enum ContractRequestStatus
{
    Submitted = 1,
    UnderReview = 2,
    Approved = 3,
    Rejected = 4,
    WaitForPay = 5,
    WaitForSignature = 5,
    Draft = 6,
    Cancelled = 7,
    AwaitingRequesterInfo = 8
}
