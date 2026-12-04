namespace ContractPlatform.Domain.Enums;

public enum AuditAction
{
    ContractRequestCreated = 1,
    ContractRequestSubmitted = 2,
    ContractRequestTemplateSelected = 3,
    ContractRequestStatusChanged = 4,
    ContractRequestApproved = 5,
    ContractRequestRejected = 6,
    ContractRequestCancelled = 7,
    ContractRequestAmendmentCreated = 8,
    ContractCreated = 9,
    ContractFinalized = 10,
    ContractVersionCreated = 11,
    ContractSigned = 12,
    ContractPaymentIssued = 13,
    ContractPaymentPaid = 14,
    ContractPaymentSettled = 15,
    SignatureOtpRequested = 16,
    PartyCreated = 17,
    PartyBaleWalletRegistered = 18,
    PartyBaleWalletUpdated = 19,
    TemplateCreated = 20,
    TemplateUpdated = 21,
    UserCreated = 22,
    UserUpdated = 23,
    UserStatusChanged = 24,
    UserPermissionsChanged = 25
}
