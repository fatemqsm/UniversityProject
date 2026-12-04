using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// AuditLogs used to store Persian labels in Action / PreviousStatus / NewStatus.
    /// They now store enum member names; labels are applied when reading (AuditText).
    /// No schema change: this migration only rewrites existing rows.
    /// </summary>
    public partial class AuditLogEnumValues : Migration
    {
        private static readonly (string Name, string Label)[] Actions =
        [
            ("ContractRequestCreated", "ایجاد درخواست"),
            ("ContractRequestSubmitted", "ارسال درخواست"),
            ("ContractRequestTemplateSelected", "انتخاب قالب"),
            ("ContractRequestStatusChanged", "تغییر وضعیت"),
            ("ContractRequestApproved", "تأیید درخواست"),
            ("ContractRequestRejected", "رد درخواست"),
            ("ContractRequestCancelled", "لغو درخواست"),
            ("ContractRequestAmendmentCreated", "ایجاد اصلاحیه"),
            ("ContractCreated", "ایجاد قرارداد"),
            ("ContractFinalized", "نهایی‌سازی قرارداد"),
            ("ContractVersionCreated", "ایجاد نسخه قرارداد"),
            ("ContractSigned", "امضای قرارداد"),
            ("ContractPaymentIssued", "صدور صورتحساب"),
            ("ContractPaymentPaid", "پرداخت مبلغ قرارداد"),
            ("ContractPaymentSettled", "واریز به کیف طرف قرارداد"),
            ("SignatureOtpRequested", "درخواست کد امضا"),
            ("PartyCreated", "ایجاد طرف قرارداد"),
            ("PartyBaleWalletRegistered", "ثبت کیف‌پول بله"),
            ("PartyBaleWalletUpdated", "به‌روزرسانی کیف‌پول بله"),
            ("TemplateCreated", "ایجاد قالب"),
            ("TemplateUpdated", "ویرایش قالب"),
        ];

        // EntityType null = any entity. Two labels were shared by different enums,
        // so those are resolved by the row's EntityType.
        private static readonly (string Name, string Label, string EntityType)[] Statuses =
        [
            ("Draft", "پیش‌نویس", "ContractRequest"),
            ("DraftGenerated", "پیش‌نویس", null),
            ("InvoiceSent", "در انتظار پرداخت", "ContractPayment"),
            ("PendingPayment", "در انتظار پرداخت", null),
            ("Submitted", "ثبت‌شده", null),
            ("UnderReview", "در حال بررسی", null),
            ("AwaitingRequesterInfo", "نیازمند تکمیل اطلاعات متقاضی قرارداد", null),
            ("Approved", "تأییدشده", null),
            ("Rejected", "ردشده", null),
            ("Cancelled", "لغوشده", null),
            ("Negotiation", "مذاکره", null),
            ("Final", "نهایی", null),
            ("PendingInvoice", "در انتظار صدور صورت‌حساب", null),
            ("PendingSignature", "در انتظار امضا", null),
            ("PartiallySigned", "امضای ناقص", null),
            ("Signed", "امضاشده", null),
            ("Active", "فعال", null),
            ("Expired", "منقضی", null),
            ("Terminated", "فسخ‌شده", null),
            ("None", "صادر نشده", null),
            ("NotRequired", "لازم نیست", null),
            ("Paid", "پرداخت شده، در انتظار واریز", null),
            ("SettledToPayee", "واریز به کیف طرف قرارداد", null),
            ("Failed", "ناموفق", null),
        ];

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (var (name, label) in Actions)
                migrationBuilder.Sql($"UPDATE [AuditLogs] SET [Action] = N'{name}' WHERE [Action] = N'{label}';");

            // Entity-specific mappings run first, so the generic fallback only touches the remaining rows.
            foreach (var (name, label, entityType) in Statuses.OrderBy(s => s.EntityType is null))
            {
                var filter = entityType is null ? "" : $" AND [EntityType] = N'{entityType}'";
                migrationBuilder.Sql($"UPDATE [AuditLogs] SET [PreviousStatus] = N'{name}' WHERE [PreviousStatus] = N'{label}'{filter};");
                migrationBuilder.Sql($"UPDATE [AuditLogs] SET [NewStatus] = N'{name}' WHERE [NewStatus] = N'{label}'{filter};");
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            foreach (var (name, label) in Actions)
                migrationBuilder.Sql($"UPDATE [AuditLogs] SET [Action] = N'{label}' WHERE [Action] = N'{name}';");

            foreach (var (name, label, _) in Statuses)
            {
                migrationBuilder.Sql($"UPDATE [AuditLogs] SET [PreviousStatus] = N'{label}' WHERE [PreviousStatus] = N'{name}';");
                migrationBuilder.Sql($"UPDATE [AuditLogs] SET [NewStatus] = N'{label}' WHERE [NewStatus] = N'{name}';");
            }
        }
    }
}
