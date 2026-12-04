using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Payments.Dtos;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Application.Features.Payments;

internal static class ContractPaymentMapping
{
    public static ContractPaymentDto ToDto(
        Contract contract,
        ContractPayment? payment,
        Party? payer,
        Party? payee,
        ICurrentUser user)
    {
        var payerPartyId = payment?.PayerPartyId ?? contract.PaymentPayerPartyId;
        var payeePartyId = payment?.PayeePartyId ?? contract.PaymentPayeePartyId;
        var isPayee = ContractPaymentIssue.CurrentUserIsPayee(user, payeePartyId);
        var isPayer = ContractPaymentIssue.CurrentUserIsPayer(user, payerPartyId);
        var awaitingInvoice = contract.Status == ContractStatus.PendingInvoice;
        var awaitingPayment = contract.Status == ContractStatus.PendingPayment;
        var openOrNone = payment is null || payment.Status is ContractPaymentStatus.Failed or ContractPaymentStatus.Rejected;
        var canIssueInvoice = contract.RequiresPayment && (awaitingInvoice || awaitingPayment) && isPayee && openOrNone;
        var invoiceReady = awaitingPayment
            && isPayer
            && payment is { Status: ContractPaymentStatus.InvoiceSent, InvoiceLink: not null };
        var payeeHasCredentials = payee?.HasBaleCredentials == true;
        var currentPartyHasWallet = isPayee && payeeHasCredentials;
        var currentPartyWalletId = isPayee ? payee?.BaleWalletId : null;
        var currentPartyBotToken = isPayee ? payee?.BaleBotToken : null;

        return new ContractPaymentDto(
            payment?.Id,
            contract.Id,
            payment?.Status.ToString()
                ?? (contract.RequiresPayment && (awaitingInvoice || awaitingPayment) ? "None" : "NotRequired"),
            payment?.AmountRial,
            payment?.Title,
            payment?.Description,
            payment?.InvoiceLink,
            isPayee ? payment?.PayeeWalletId ?? payee?.BaleWalletId : null,
            payerPartyId,
            payeePartyId,
            payment?.PaidAt,
            payment?.SettledAt,
            canIssueInvoice,
            invoiceReady,
            false,
            payeeHasCredentials,
            currentPartyHasWallet,
            canIssueInvoice && !payeeHasCredentials,
            currentPartyWalletId,
            currentPartyBotToken);
    }

    public static async Task<ContractPaymentDto> ToDtoAsync(
        Contract contract,
        ContractPayment? payment,
        Party? payer,
        Party? payee,
        ICurrentUser user,
        IBaleBotClient bale,
        CancellationToken cancellationToken)
    {
        var dto = ToDto(contract, payment, payer, payee, user);
        if (!dto.CanPay || payment is null || string.IsNullOrWhiteSpace(payment.InvoiceLink))
            return dto;
        if (payment.InvoiceLink.StartsWith("test:", StringComparison.Ordinal))
            return dto;

        var creds = ContractPaymentBaleCredentials.For(payment, payee);
        var url = await bale.CreateBotStartPayUrlAsync(
            creds.BotToken,
            creds.ProviderToken,
            payment.InvoicePayload,
            cancellationToken);
        return dto with { BalePayUrl = url };
    }
}
