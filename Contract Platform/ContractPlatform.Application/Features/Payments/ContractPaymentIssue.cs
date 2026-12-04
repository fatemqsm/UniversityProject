using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Entities;

namespace ContractPlatform.Application.Features.Payments;

internal static class ContractPaymentIssue
{
    public static bool CurrentUserIsPayee(ICurrentUser user, Guid payeePartyId)
        => user.BelongsTo(payeePartyId);

    public static bool CurrentUserIsPayer(ICurrentUser user, Guid payerPartyId)
        => user.BelongsTo(payerPartyId);

    public static async Task<(Party Payer, Party Payee)> LoadPartiesAsync(
        Contract contract,
        IPartyRepository parties,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var payer = await parties.GetByIdAsync(tenantId, contract.PaymentPayerPartyId, cancellationToken)
            ?? throw new NotFoundException("طرف پرداخت‌کننده یافت نشد.");
        var payee = await parties.GetByIdAsync(tenantId, contract.PaymentPayeePartyId, cancellationToken)
            ?? throw new NotFoundException("طرف دریافت‌کننده یافت نشد.");
        return (payer, payee);
    }

    public static void EnsureAmountWhenPayee(ICurrentUser user, bool requiresPayment, Guid payeePartyId, int? amountRial)
    {
        if (!requiresPayment || !CurrentUserIsPayee(user, payeePartyId))
            return;
        if (amountRial is not int || amountRial <= 0)
            throw new DomainException("payment.amount.invalid", "مبلغ پرداخت باید بزرگ‌تر از صفر باشد.");
    }

    public static void EnsureAmountWhenPayee(ICurrentUser user, Contract contract, int? amountRial)
        => EnsureAmountWhenPayee(user, contract.RequiresPayment, contract.PaymentPayeePartyId, amountRial);

    public static async Task<ContractPayment?> CreateInvoiceIfCurrentUserIsPayeeAsync(
        Contract contract,
        ICurrentUser user,
        int? amountRial,
        string? payeeBaleBotToken,
        string? payeeBaleWalletId,
        IPartyRepository parties,
        IContractPaymentRepository payments,
        IBaleBotClient bale,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        if (!contract.RequiresPayment || !CurrentUserIsPayee(user, contract.PaymentPayeePartyId))
            return null;

        EnsureAmountWhenPayee(user, contract, amountRial);
        var (payer, payee) = await LoadPartiesAsync(contract, parties, tenantId, cancellationToken);
        return await CreateInvoiceAsync(
            contract, payer, payee, amountRial!.Value, payeeBaleBotToken, payeeBaleWalletId, user.UserId, payments, bale, cancellationToken);
    }

    public static async Task<ContractPayment> CreateInvoiceAsync(
        Contract contract,
        Party payer,
        Party payee,
        int amountRial,
        string? payeeBaleBotToken,
        string? payeeBaleWalletId,
        Guid createdByUserId,
        IContractPaymentRepository payments,
        IBaleBotClient bale,
        CancellationToken cancellationToken)
    {
        contract.EnsureCanIssueInvoice();
        payee.EnsureBaleCredentials(payeeBaleBotToken, payeeBaleWalletId);

        var title = Truncate($"قرارداد {contract.ContractNumber}", 32);
        var description = Truncate($"پرداخت قرارداد {contract.ContractNumber} به {payee.Name}", 255);
        var payment = ContractPayment.Issue(
            contract.Id,
            payer.Id,
            payee.Id,
            amountRial,
            title,
            description,
            payee.BaleBotToken!,
            payee.BaleWalletId!,
            createdByUserId);

        var invoiceLink = await bale.CreateInvoiceLinkAsync(
            payment.Title,
            payment.Description,
            payment.InvoicePayload,
            [new BaleLabeledPrice(payment.Title, payment.AmountRial)],
            payment.PayeeBotToken,
            payment.PayeeWalletId,
            cancellationToken);
        payment.AssignInvoiceLink(invoiceLink);
        payments.Add(payment);
        contract.MarkInvoiceIssued();
        return payment;
    }

    private static string Truncate(string value, int max)
        => value.Length <= max ? value : value[..max];
}
