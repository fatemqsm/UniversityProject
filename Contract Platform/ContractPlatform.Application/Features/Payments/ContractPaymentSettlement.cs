using ContractPlatform.Application.Abstractions;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Application.Features.Payments;

internal static class ContractPaymentSettlement
{
    public static async Task TryCompleteAsync(
        Contract contract,
        ContractPayment payment,
        BaleTransaction? transaction,
        bool isTestProvider,
        IAppDbContext db,
        IAuditLogger audit,
        CancellationToken cancellationToken)
    {
        var inquiryStatus = transaction?.Status;
        var confirmedPaid = string.Equals(inquiryStatus, "paid", StringComparison.OrdinalIgnoreCase)
            || (isTestProvider && payment.Status == ContractPaymentStatus.Paid);

        if (payment.Status == ContractPaymentStatus.InvoiceSent && confirmedPaid && transaction is not null)
            payment.MarkPaid(payment.AmountRial, payment.InvoicePayload, transaction.Id, null);

        if (payment.Status != ContractPaymentStatus.Paid || !confirmedPaid)
            return;

        payment.SettleToPayee(payment.PayeeWalletId, isTestProvider ? "paid" : "paid");
        if (contract.Status == ContractStatus.PendingPayment)
            contract.ReleaseForSignature();

        await db.SaveChangesAsync(cancellationToken);
        await audit.WriteAsync(
            AuditAction.ContractPaymentSettled,
            AuditEntityType.ContractPayment,
            payment.Id,
            contract.Id,
            previousStatus: ContractPaymentStatus.Paid,
            newStatus: payment.Status,
            data: new { payment.PayeeWalletId, InquiryStatus = inquiryStatus, isTestProvider },
            cancellationToken: cancellationToken);
    }
}
