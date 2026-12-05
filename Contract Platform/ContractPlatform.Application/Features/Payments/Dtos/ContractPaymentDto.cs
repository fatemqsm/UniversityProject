using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Payments.Dtos;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="ContractId">شناسهٔ قرارداد.</param>
/// <param name="Status">وضعیت رکورد.</param>
/// <param name="AmountRial">مبلغ پرداخت به ریال.</param>
/// <param name="Title">عنوان نمایشی.</param>
/// <param name="Description">توضیح تکمیلی رکورد.</param>
/// <param name="InvoiceLink">پیوند فاکتور پرداخت.</param>
/// <param name="PayeeWalletId">شناسهٔ کیف پول دریافت‌کنندهٔ وجه.</param>
/// <param name="PayerPartyId">شناسهٔ طرف پرداخت‌کننده.</param>
/// <param name="PayeePartyId">شناسهٔ طرف دریافت‌کنندهٔ وجه.</param>
/// <param name="PaidAt">زمان انجام پرداخت.</param>
/// <param name="SettledAt">زمان تسویهٔ پرداخت.</param>
/// <param name="CanIssueInvoice">امکان صدور فاکتور برای کاربر.</param>
/// <param name="CanPay">امکان پرداخت برای کاربر.</param>
/// <param name="PayerHasBaleWallet">وضعیت ثبت کیف پول بله برای پرداخت‌کننده.</param>
/// <param name="PayeeHasBaleWallet">وضعیت ثبت کیف پول بله برای دریافت‌کننده.</param>
/// <param name="CurrentPartyHasBaleWallet">وضعیت ثبت کیف پول بله برای طرف فعلی.</param>
/// <param name="NeedsBaleWallet">نیاز به ثبت کیف پول بله.</param>
/// <param name="CurrentPartyBaleWalletId">شناسهٔ کیف پول بلهٔ طرف فعلی.</param>
/// <param name="CurrentPartyBaleBotToken">توکن ربات بلهٔ طرف فعلی.</param>
/// <param name="BalePayUrl">نشانی پرداخت در بله.</param>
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
    /// <summary>عنوان نمایشی وضعیت.</summary>
    public string StatusLabel => AuditText.Label(Status);
}
