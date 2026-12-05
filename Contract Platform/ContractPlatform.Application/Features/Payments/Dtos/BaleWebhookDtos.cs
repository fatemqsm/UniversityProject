using System.Text.Json.Serialization;

namespace ContractPlatform.Application.Features.Payments.Dtos;

public sealed class BaleUpdateDto
{
    /// <summary>شناسهٔ رویداد بله.</summary>
    [JsonPropertyName("update_id")]
    public int UpdateId { get; set; }

    /// <summary>درخواست بررسی فاکتور پیش از پرداخت.</summary>
    [JsonPropertyName("pre_checkout_query")]
    public BalePreCheckoutQueryDto? PreCheckoutQuery { get; set; }

    /// <summary>پیام دریافتی از بله.</summary>
    [JsonPropertyName("message")]
    public BaleWebhookMessageDto? Message { get; set; }
}

public sealed class BalePreCheckoutQueryDto
{
    /// <summary>شناسهٔ مورد در بله.</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>کد واحد پول پرداخت.</summary>
    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;

    /// <summary>مبلغ کل اعلام‌شده در رویداد پرداخت.</summary>
    [JsonPropertyName("total_amount")]
    public int TotalAmount { get; set; }

    /// <summary>دادهٔ همراه فاکتور برای شناسایی پرداخت.</summary>
    [JsonPropertyName("invoice_payload")]
    public string InvoicePayload { get; set; } = string.Empty;
}

public sealed class BaleWebhookMessageDto
{
    /// <summary>متن پیام.</summary>
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    /// <summary>کاربر فرستندهٔ پیام.</summary>
    [JsonPropertyName("from")]
    public BaleWebhookUserDto? From { get; set; }

    /// <summary>گفت‌وگوی مرتبط با پیام.</summary>
    [JsonPropertyName("chat")]
    public BaleWebhookChatDto? Chat { get; set; }

    /// <summary>جزئیات پرداخت موفق.</summary>
    [JsonPropertyName("successful_payment")]
    public BaleSuccessfulPaymentDto? SuccessfulPayment { get; set; }
}

public sealed class BaleWebhookUserDto
{
    /// <summary>شناسهٔ مورد در بله.</summary>
    [JsonPropertyName("id")]
    public long Id { get; set; }
}

public sealed class BaleWebhookChatDto
{
    /// <summary>شناسهٔ مورد در بله.</summary>
    [JsonPropertyName("id")]
    public long Id { get; set; }
}

public sealed class BaleSuccessfulPaymentDto
{
    /// <summary>کد واحد پول پرداخت.</summary>
    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;

    /// <summary>مبلغ کل اعلام‌شده در رویداد پرداخت.</summary>
    [JsonPropertyName("total_amount")]
    public int TotalAmount { get; set; }

    /// <summary>دادهٔ همراه فاکتور برای شناسایی پرداخت.</summary>
    [JsonPropertyName("invoice_payload")]
    public string InvoicePayload { get; set; } = string.Empty;

    /// <summary>شناسهٔ تراکنش در پیام‌رسان.</summary>
    [JsonPropertyName("telegram_payment_charge_id")]
    public string TelegramPaymentChargeId { get; set; } = string.Empty;

    /// <summary>شناسهٔ تراکنش نزد ارائه‌دهندهٔ پرداخت.</summary>
    [JsonPropertyName("provider_payment_charge_id")]
    public string? ProviderPaymentChargeId { get; set; }
}
