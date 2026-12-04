using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Payments.Dtos;

public sealed record ContractPaymentDto(
    Guid? Id,
    Guid ContractId,
    string Status,
    int? AmountRial,
    string? Title,
    string? Description,
    string? InvoiceLink,
    string? PayeeWalletId,
    Guid PayerPartyId,
    Guid PayeePartyId,
    DateTime? PaidAt,
    DateTime? SettledAt,
    bool CanIssueInvoice,
    bool CanPay,
    bool PayerHasBaleWallet,
    bool PayeeHasBaleWallet,
    bool CurrentPartyHasBaleWallet,
    bool NeedsBaleWallet,
    string? CurrentPartyBaleWalletId,
    string? CurrentPartyBaleBotToken = null,
    string? BalePayUrl = null)
{
    public string StatusLabel => AuditText.Label(Status);
}
