using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Payments.Dtos;
using ContractPlatform.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ContractPlatform.Application.Features.Payments.Commands.HandleBaleWebhook;

public sealed class HandleBaleWebhookCommandHandler(
    IContractPaymentRepository payments,
    IAppDbContext db,
    IBaleBotClient bale,
    ICurrentUserSetter currentUser,
    IAuditLogger audit,
    ILogger<HandleBaleWebhookCommandHandler> logger) : IRequestHandler<HandleBaleWebhookCommand>
{
    public async Task Handle(HandleBaleWebhookCommand request, CancellationToken cancellationToken)
    {
        if (request.Update.PreCheckoutQuery is { } checkout)
        {
            await AnswerPreCheckoutAsync(checkout, cancellationToken);
            return;
        }

        if (request.Update.Message?.SuccessfulPayment is { } successful)
        {
            await CompleteSuccessfulPaymentAsync(successful, cancellationToken);
            return;
        }

        if (request.Update.Message is { } message)
            await TrySendInvoiceForStartAsync(message, cancellationToken);
    }

    private async Task AnswerPreCheckoutAsync(
        BalePreCheckoutQueryDto checkout,
        CancellationToken cancellationToken)
    {
        var ok = true;
        string? error = null;
        string botToken = string.Empty;
        string providerToken = string.Empty;
        try
        {
            var payment = await payments.GetByInvoicePayloadIgnoreFiltersAsync(checkout.InvoicePayload, cancellationToken);
            if (payment is not null)
            {
                var creds = ContractPaymentBaleCredentials.For(payment);
                botToken = creds.BotToken;
                providerToken = creds.ProviderToken;
            }
            if (payment is null)
            {
                ok = false;
                error = "صورتحساب یافت نشد.";
            }
            else if (payment.Status != ContractPaymentStatus.InvoiceSent)
            {
                ok = false;
                error = "این صورتحساب دیگر قابل پرداخت نیست.";
            }
            else if (!string.Equals(checkout.Currency, "IRR", StringComparison.OrdinalIgnoreCase))
            {
                ok = false;
                error = "واحد پول باید ریال باشد.";
            }
            else if (checkout.TotalAmount != payment.AmountRial)
            {
                ok = false;
                error = "مبلغ پرداخت با صورتحساب هم‌خوانی ندارد.";
            }
            else if (payment.Contract.Status != ContractStatus.PendingPayment)
            {
                ok = false;
                error = "قرارداد در وضعیت پرداخت نیست.";
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Pre-checkout validation failed for {Payload}", checkout.InvoicePayload);
            ok = false;
            error = "امکان تأیید پرداخت وجود ندارد.";
        }

        await bale.AnswerPreCheckoutQueryAsync(checkout.Id, ok, error, botToken, providerToken, cancellationToken);
    }

    private async Task CompleteSuccessfulPaymentAsync(
        BaleSuccessfulPaymentDto successful,
        CancellationToken cancellationToken)
    {
        var payment = await payments.GetByInvoicePayloadIgnoreFiltersAsync(successful.InvoicePayload, cancellationToken)
            ?? throw new NotFoundException("پرداخت متناظر با وب‌هوک بله یافت نشد.");

        var tenantId = payment.PayerParty.TenantId;
        // No signed-in user here: act as the payer party's earliest active user, else its earliest user
        // (a party always has one). For parties with a single user this is the user it always was.
        var actor = await db.Users.IgnoreQueryFilters().AsNoTracking()
            .Where(u => u.PartyId == payment.PayerPartyId)
            .OrderByDescending(u => u.IsActive)
            .ThenBy(u => u.CreatedAt)
            .Select(u => new { u.Id, u.Email })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException("پرداخت‌کننده کاربری ندارد.");
        // A system request: no permissions are attached, and none are checked (RequestPermissions).
        currentUser.Set(
            actor.Id,
            tenantId,
            [payment.PayerPartyId],
            actor.Email,
            null,
            null);

        payment.MarkPaid(
            successful.TotalAmount,
            successful.InvoicePayload,
            successful.TelegramPaymentChargeId,
            successful.ProviderPaymentChargeId);
        await db.SaveChangesAsync(cancellationToken);
        await audit.WriteAsync(
            AuditAction.ContractPaymentPaid,
            AuditEntityType.ContractPayment,
            payment.Id,
            payment.ContractId,
            data: new { successful.TelegramPaymentChargeId, successful.TotalAmount },
            cancellationToken: cancellationToken);

        BaleTransaction? transaction = null;
        var creds = ContractPaymentBaleCredentials.For(payment);
        try
        {
            transaction = await bale.InquireTransactionAsync(
                successful.TelegramPaymentChargeId,
                creds.BotToken,
                creds.ProviderToken,
                cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Bale inquireTransaction failed for payment {PaymentId}", payment.Id);
            if (!bale.IsTestProvider(creds.ProviderToken))
                return;
        }

        await ContractPaymentSettlement.TryCompleteAsync(
            payment.Contract,
            payment,
            transaction,
            bale.IsTestProvider(creds.ProviderToken),
            db,
            audit,
            cancellationToken);
    }

    private async Task TrySendInvoiceForStartAsync(
        BaleWebhookMessageDto message,
        CancellationToken cancellationToken)
    {
        var payload = ParseStartPayload(message.Text);
        if (payload is null)
            return;

        var chatId = message.Chat?.Id ?? message.From?.Id ?? 0;
        if (chatId == 0)
            return;

        try
        {
            var payment = await payments.GetByInvoicePayloadIgnoreFiltersAsync(payload, cancellationToken);
            if (payment is null || payment.Status != ContractPaymentStatus.InvoiceSent)
                return;
            if (payment.Contract.Status != ContractStatus.PendingPayment)
                return;

            var creds = ContractPaymentBaleCredentials.For(payment);
            await bale.SendInvoiceAsync(
                chatId,
                payment.Title,
                payment.Description,
                payment.InvoicePayload,
                [new BaleLabeledPrice(payment.Title, payment.AmountRial)],
                creds.BotToken,
                creds.ProviderToken,
                cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Sending Bale invoice for start payload {Payload} failed", payload);
        }
    }

    private static string? ParseStartPayload(string? text)
    {
        if (string.IsNullOrWhiteSpace(text) || !text.StartsWith("/start", StringComparison.OrdinalIgnoreCase))
            return null;
        var parts = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2)
            return null;
        var token = parts[1].Trim();
        if (token.Length != 33 || token[0] is not ('p' or 'P'))
            return null;
        return token[1..].ToLowerInvariant();
    }
}
