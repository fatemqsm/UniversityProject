namespace ContractPlatform.Domain.Enums;

public enum ContractStatus
{
    DraftGenerated = 1,
    Negotiation = 2,
    Final = 3,
    PendingSignature = 4,
    PartiallySigned = 5,
    Signed = 6,
    Active = 7,
    Cancelled = 8,
    Expired = 9,
    Terminated = 10,
    PendingPayment = 11,
    PendingInvoice = 12
}
