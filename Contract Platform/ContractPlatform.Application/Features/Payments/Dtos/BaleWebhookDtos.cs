using System.Text.Json.Serialization;

namespace ContractPlatform.Application.Features.Payments.Dtos;

public sealed class BaleUpdateDto
{
    [JsonPropertyName("update_id")]
    public int UpdateId { get; set; }

    [JsonPropertyName("pre_checkout_query")]
    public BalePreCheckoutQueryDto? PreCheckoutQuery { get; set; }

    [JsonPropertyName("message")]
    public BaleWebhookMessageDto? Message { get; set; }
}

public sealed class BalePreCheckoutQueryDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;

    [JsonPropertyName("total_amount")]
    public int TotalAmount { get; set; }

    [JsonPropertyName("invoice_payload")]
    public string InvoicePayload { get; set; } = string.Empty;
}

public sealed class BaleWebhookMessageDto
{
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    [JsonPropertyName("from")]
    public BaleWebhookUserDto? From { get; set; }

    [JsonPropertyName("chat")]
    public BaleWebhookChatDto? Chat { get; set; }

    [JsonPropertyName("successful_payment")]
    public BaleSuccessfulPaymentDto? SuccessfulPayment { get; set; }
}

public sealed class BaleWebhookUserDto
{
    [JsonPropertyName("id")]
    public long Id { get; set; }
}

public sealed class BaleWebhookChatDto
{
    [JsonPropertyName("id")]
    public long Id { get; set; }
}

public sealed class BaleSuccessfulPaymentDto
{
    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;

    [JsonPropertyName("total_amount")]
    public int TotalAmount { get; set; }

    [JsonPropertyName("invoice_payload")]
    public string InvoicePayload { get; set; } = string.Empty;

    [JsonPropertyName("telegram_payment_charge_id")]
    public string TelegramPaymentChargeId { get; set; } = string.Empty;

    [JsonPropertyName("provider_payment_charge_id")]
    public string? ProviderPaymentChargeId { get; set; }
}
