using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Application.Common;

// Persian labels for audit rows; applied when reading, never stored.
public static class AuditText
{
    public static string Action(AuditAction action)
        => Actions.TryGetValue(action, out var label) ? label : action.ToString();

    public static string? Status(string? status)
        => string.IsNullOrWhiteSpace(status)
            ? status
            : Statuses.TryGetValue(status, out var label) ? label : status;

    public static string Label(string? status)
        => Status(status) ?? status ?? "";

    private static readonly Dictionary<AuditAction, string> Actions = new()
    {
        [AuditAction.ContractRequestCreated] = "ایجاد درخواست",
        [AuditAction.ContractRequestSubmitted] = "ارسال درخواست",
        [AuditAction.ContractRequestTemplateSelected] = "انتخاب قالب",
        [AuditAction.ContractRequestStatusChanged] = "تغییر وضعیت",
        [AuditAction.ContractRequestApproved] = "تأیید درخواست",
        [AuditAction.ContractRequestRejected] = "رد درخواست",
        [AuditAction.ContractRequestCancelled] = "لغو درخواست",
        [AuditAction.ContractRequestAmendmentCreated] = "ایجاد اصلاحیه",
        [AuditAction.ContractCreated] = "ایجاد قرارداد",
        [AuditAction.ContractFinalized] = "نهایی‌سازی قرارداد",
        [AuditAction.ContractVersionCreated] = "ایجاد نسخه قرارداد",
        [AuditAction.ContractSigned] = "امضای قرارداد",
        [AuditAction.ContractPaymentIssued] = "صدور صورتحساب",
        [AuditAction.ContractPaymentPaid] = "پرداخت مبلغ قرارداد",
        [AuditAction.ContractPaymentSettled] = "واریز به کیف طرف قرارداد",
        [AuditAction.SignatureOtpRequested] = "درخواست کد امضا",
        [AuditAction.PartyCreated] = "ایجاد طرف قرارداد",
        [AuditAction.PartyBaleWalletRegistered] = "ثبت کیف‌پول بله",
        [AuditAction.PartyBaleWalletUpdated] = "به‌روزرسانی کیف‌پول بله",
        [AuditAction.TemplateCreated] = "ایجاد قالب",
        [AuditAction.TemplateUpdated] = "ویرایش قالب",
        [AuditAction.UserCreated] = "ایجاد کاربر",
        [AuditAction.UserUpdated] = "ویرایش کاربر",
        [AuditAction.UserStatusChanged] = "تغییر وضعیت کاربر",
        [AuditAction.UserPermissionsChanged] = "تغییر دسترسی‌های کاربر",
    };

    private static readonly Dictionary<string, string> Statuses = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Draft"] = "پیش‌نویس",
        ["Submitted"] = "ثبت‌شده",
        ["UnderReview"] = "در حال بررسی",
        ["AwaitingRequesterInfo"] = "نیازمند تکمیل اطلاعات متقاضی قرارداد",
        ["Approved"] = "تأییدشده",
        ["Rejected"] = "ردشده",
        ["Cancelled"] = "لغوشده",
        ["DraftGenerated"] = "پیش‌نویس",
        ["Negotiation"] = "مذاکره",
        ["Final"] = "نهایی",
        ["PendingInvoice"] = "در انتظار صدور صورت‌حساب",
        ["PendingPayment"] = "در انتظار پرداخت",
        ["PendingSignature"] = "در انتظار امضا",
        ["PartiallySigned"] = "امضای ناقص",
        ["Signed"] = "امضاشده",
        ["Active"] = "فعال",
        ["ExpiringSoon"] = "نزدیک به انقضا",
        ["Expired"] = "منقضی",
        ["Terminated"] = "فسخ‌شده",
        ["Pending"] = "در انتظار امضا",
        ["Published"] = "منتشرشده",
        ["Archived"] = "بایگانی",
        ["Global"] = "سراسری",
        ["Organization"] = "سازمانی",
        ["None"] = "صادر نشده",
        ["NotRequired"] = "لازم نیست",
        ["InvoiceSent"] = "در انتظار پرداخت",
        ["Paid"] = "پرداخت شده، در انتظار واریز",
        ["SettledToPayee"] = "واریز به کیف طرف قرارداد",
        ["Failed"] = "ناموفق",
    };
}
