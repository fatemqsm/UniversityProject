using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.DomainEvents;
using ContractPlatform.Domain.DomainServices;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Domain.Entities;

public sealed class ContractPayment : AggregateRoot
{
    public Guid ContractId { get; private set; }
    public Contract Contract { get; private set; } = null!;
    public Guid PayerPartyId { get; private set; }
    public Party PayerParty { get; private set; } = null!;
    public Guid PayeePartyId { get; private set; }
    public Party PayeeParty { get; private set; } = null!;
    // The user who issued the invoice.
    public Guid CreatedByUserId { get; private set; }
    public User CreatedByUser { get; private set; } = null!;
    public int AmountRial { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string InvoicePayload { get; private set; } = string.Empty;
    public string? InvoiceLink { get; private set; }
    public string PayeeBotToken { get; private set; } = string.Empty;
    public string PayeeWalletId { get; private set; } = string.Empty;
    public ContractPaymentStatus Status { get; private set; }
    public string? BaleChargeId { get; private set; }
    public string? ProviderChargeId { get; private set; }
    public DateTime? PaidAt { get; private set; }
    public DateTime? SettledAt { get; private set; }

    private ContractPayment() { }

    public static ContractPayment Issue(
        Guid contractId,
        Guid payerPartyId,
        Guid payeePartyId,
        int amountRial,
        string title,
        string description,
        string payeeBotToken,
        string payeeWalletId,
        Guid createdByUserId)
    {
        if (contractId == Guid.Empty)
            throw new DomainException("payment.contract.required", "قرارداد برای پرداخت الزامی است.");
        if (createdByUserId == Guid.Empty)
            throw new DomainException("payment.user.required", "کاربر صادرکننده صورتحساب الزامی است.");
        if (payerPartyId == Guid.Empty || payeePartyId == Guid.Empty)
            throw new DomainException("payment.party.required", "طرفین پرداخت الزامی هستند.");
        if (payerPartyId == payeePartyId)
            throw new DomainException("payment.party.same", "متقاضی قرارداد و طرف قرارداد نمی‌توانند یکسان باشند.");
        if (amountRial <= 0)
            throw new DomainException("payment.amount.invalid", "مبلغ پرداخت باید بزرگ‌تر از صفر باشد.");

        var normalizedTitle = RequireLength(title, 1, 32, "payment.title.invalid", "عنوان صورتحساب باید بین ۱ تا ۳۲ کاراکتر باشد.");
        var normalizedDescription = RequireLength(description, 1, 255, "payment.description.invalid", "شرح صورتحساب باید بین ۱ تا ۲۵۵ کاراکتر باشد.");
        var bot = RequireLength(payeeBotToken, 1, 100, "payment.payee.bot.required", "توکن بازوی بله طرف قرارداد الزامی است.");
        var wallet = RequireLength(payeeWalletId, 1, 100, "payment.payee.wallet.required", "شناسه کیف‌پول بله طرف قرارداد الزامی است.");

        var payment = new ContractPayment
        {
            Id = Guid.NewGuid(),
            ContractId = contractId,
            PayerPartyId = payerPartyId,
            PayeePartyId = payeePartyId,
            AmountRial = amountRial,
            Title = normalizedTitle,
            Description = normalizedDescription,
            PayeeBotToken = bot,
            PayeeWalletId = wallet,
            CreatedByUserId = createdByUserId,
            Status = ContractPaymentStatus.InvoiceSent,
            CreatedAt = DateTime.UtcNow
        };
        payment.InvoicePayload = payment.Id.ToString("N");
        payment.Raise(new ContractPaymentIssued(payment.Id, contractId, amountRial));
        return payment;
    }

    public void AssignInvoiceLink(string invoiceLink)
    {
        EnsureOpen();
        if (string.IsNullOrWhiteSpace(invoiceLink))
            throw new DomainException("payment.invoice.link.required", "شناسه پرداخت بله خالی است.");
        InvoiceLink = invoiceLink.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reject(string? errorMessage)
    {
        if (Status is ContractPaymentStatus.Paid or ContractPaymentStatus.SettledToPayee)
            throw new DomainException("payment.already.completed", "این پرداخت قبلاً نهایی شده است.");
        TransitionTo(ContractPaymentStatus.Rejected);
        UpdatedAt = DateTime.UtcNow;
        _ = errorMessage;
    }

    public void MarkFailed()
    {
        if (Status is ContractPaymentStatus.SettledToPayee)
            throw new DomainException("payment.already.settled", "پرداخت تسویه‌شده را نمی‌توان ناموفق کرد.");
        if (Status is ContractPaymentStatus.Failed or ContractPaymentStatus.Rejected)
            return;
        TransitionTo(ContractPaymentStatus.Failed);
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkPaid(int totalAmount, string invoicePayload, string baleChargeId, string? providerChargeId)
    {
        if (Status is ContractPaymentStatus.Paid or ContractPaymentStatus.SettledToPayee)
        {
            EnsureMatches(totalAmount, invoicePayload);
            return;
        }

        if (Status is not ContractPaymentStatus.InvoiceSent)
            throw new DomainException("payment.cannot.mark.paid", "این پرداخت قابل ثبت به‌عنوان پرداخت‌شده نیست.");

        EnsureMatches(totalAmount, invoicePayload);
        if (string.IsNullOrWhiteSpace(baleChargeId))
            throw new DomainException("payment.charge.required", "شناسه پرداخت بله الزامی است.");

        BaleChargeId = baleChargeId.Trim();
        ProviderChargeId = string.IsNullOrWhiteSpace(providerChargeId) ? null : providerChargeId.Trim();
        PaidAt = DateTime.UtcNow;
        TransitionTo(ContractPaymentStatus.Paid);
        Raise(new ContractPaymentPaid(Id, ContractId, AmountRial, BaleChargeId));
    }

    public void SettleToPayee(string payeeWalletId, string inquiryStatus)
    {
        if (Status == ContractPaymentStatus.SettledToPayee)
            return;
        if (Status != ContractPaymentStatus.Paid)
            throw new DomainException("payment.not.paid", "تا قبل از پرداخت موفق نمی‌توان به کیف طرف قرارداد تسویه کرد.");
        if (!string.Equals(inquiryStatus, "paid", StringComparison.OrdinalIgnoreCase))
            throw new DomainException("payment.not.confirmed", "استعلام بله پرداخت را تأیید نکرده است.");

        var wallet = RequireLength(payeeWalletId, 1, 100, "payment.payee.wallet.required", "شناسه کیف‌پول بله طرف قرارداد الزامی است.");
        if (!string.Equals(wallet, PayeeWalletId, StringComparison.Ordinal))
            throw new DomainException("payment.payee.wallet.mismatch", "کیف‌پول طرف قرارداد با صورتحساب هم‌خوانی ندارد.");

        SettledAt = DateTime.UtcNow;
        TransitionTo(ContractPaymentStatus.SettledToPayee);
        Raise(new ContractPaymentSettled(Id, ContractId, PayeePartyId, AmountRial));
    }

    public bool IsOpen => Status is ContractPaymentStatus.InvoiceSent or ContractPaymentStatus.Paid;

    private void EnsureOpen()
    {
        if (!IsOpen)
            throw new DomainException("payment.not.open", "این پرداخت دیگر باز نیست.");
    }

    private void EnsureMatches(int totalAmount, string invoicePayload)
    {
        if (totalAmount != AmountRial)
            throw new DomainException("payment.amount.mismatch", "مبلغ پرداخت‌شده با صورتحساب هم‌خوانی ندارد.");
        if (!string.Equals(invoicePayload, InvoicePayload, StringComparison.Ordinal))
            throw new DomainException("payment.payload.mismatch", "شناسه صورتحساب با رکورد پرداخت هم‌خوانی ندارد.");
    }

    private void TransitionTo(ContractPaymentStatus next)
    {
        ContractPaymentStatusMachine.EnsureCanTransition(Status, next);
        Status = next;
        UpdatedAt = DateTime.UtcNow;
    }

    private static string RequireLength(string? value, int min, int max, string code, string message)
    {
        var trimmed = value?.Trim() ?? string.Empty;
        if (trimmed.Length < min || trimmed.Length > max)
            throw new DomainException(code, message);
        return trimmed;
    }
}
