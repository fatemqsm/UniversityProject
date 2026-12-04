using ContractPlatform.Domain.Entities;

namespace ContractPlatform.Application.Features.Payments;

internal static class ContractPaymentBaleCredentials
{
    public static (string BotToken, string ProviderToken) For(ContractPayment payment, Party? payee = null)
        => (
            FirstNonEmpty(payment.PayeeBotToken, payee?.BaleBotToken, payment.PayeeParty?.BaleBotToken),
            FirstNonEmpty(payment.PayeeWalletId, payee?.BaleWalletId, payment.PayeeParty?.BaleWalletId));

    private static string FirstNonEmpty(params string?[] values)
    {
        foreach (var value in values)
        {
            if (!string.IsNullOrWhiteSpace(value))
                return value;
        }

        return string.Empty;
    }
}
