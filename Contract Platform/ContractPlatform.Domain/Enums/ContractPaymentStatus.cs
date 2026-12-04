namespace ContractPlatform.Domain.Enums;

public enum ContractPaymentStatus
{
    InvoiceSent = 1,
    Paid = 2,
    SettledToPayee = 3,
    Failed = 4,
    Rejected = 5
}
