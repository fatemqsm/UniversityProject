using System.Collections.Concurrent;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Features.Payments.Dtos;
using ContractPlatform.Domain.Common;
using Microsoft.Extensions.Configuration;

namespace ContractPlatform.Infrastructure.Bale;

public sealed class BaleBotClient(HttpClient http, IConfiguration configuration) : IBaleBotClient
{
    private const string TestInvoicePrefix = "test:";
    private static readonly ConcurrentDictionary<string, string> BotUsernames = new(StringComparer.Ordinal);

    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public bool IsBotToken(string? token) => IsBotTokenValue(token);

    public bool IsTestProvider(string? providerToken) => IsTestProviderValue(providerToken);

    public Task<string> CreateInvoiceLinkAsync(
        string title,
        string description,
        string payload,
        IReadOnlyList<BaleLabeledPrice> prices,
        string botToken,
        string providerToken,
        CancellationToken cancellationToken)
    {
        if (IsTestProviderValue(providerToken))
            return Task.FromResult(TestInvoicePrefix + payload);

        var bot = RequireBotToken(botToken);
        var provider = RequireProviderToken(providerToken);
        return PostAsync<string>(
            "createInvoiceLink",
            new
            {
                title,
                description,
                payload,
                provider_token = provider,
                prices = prices.Select(p => new { label = p.Label, amount = p.Amount }).ToArray()
            },
            bot,
            cancellationToken);
    }

    public async Task AnswerPreCheckoutQueryAsync(
        string preCheckoutQueryId,
        bool ok,
        string? errorMessage,
        string botToken,
        string providerToken,
        CancellationToken cancellationToken)
    {
        if (IsTestProviderValue(providerToken) || !IsBotTokenValue(botToken))
            return;

        await PostAsync<JsonElement>(
            "answerPreCheckoutQuery",
            new
            {
                pre_checkout_query_id = preCheckoutQueryId,
                ok,
                error_message = ok ? null : errorMessage
            },
            botToken,
            cancellationToken);
    }

    public async Task<BaleTransaction> InquireTransactionAsync(
        string transactionId,
        string botToken,
        string providerToken,
        CancellationToken cancellationToken)
    {
        if (transactionId.StartsWith(TestInvoicePrefix, StringComparison.Ordinal) || IsTestProviderValue(providerToken))
            return new BaleTransaction(transactionId, "paid", 0, 0, 0);

        var raw = await PostAsync<JsonElement>(
            "inquireTransaction",
            new { transaction_id = transactionId },
            RequireBotToken(botToken),
            cancellationToken);
        return ParseTransaction(raw);
    }

    public async Task SendInvoiceAsync(
        long chatId,
        string title,
        string description,
        string payload,
        IReadOnlyList<BaleLabeledPrice> prices,
        string botToken,
        string providerToken,
        CancellationToken cancellationToken)
    {
        if (IsTestProviderValue(providerToken))
            return;

        var bot = RequireBotToken(botToken);
        var provider = RequireProviderToken(providerToken);
        await PostAsync<JsonElement>(
            "sendInvoice",
            new
            {
                chat_id = chatId,
                title,
                description,
                payload,
                provider_token = provider,
                prices = prices.Select(p => new { label = p.Label, amount = p.Amount }).ToArray()
            },
            bot,
            cancellationToken);
    }

    public async Task<string?> CreateBotStartPayUrlAsync(
        string botToken,
        string providerToken,
        string invoicePayload,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(invoicePayload) || IsTestProviderValue(providerToken) || !IsBotTokenValue(botToken))
            return null;

        try
        {
            var username = await GetBotUsernameAsync(botToken, cancellationToken);
            if (string.IsNullOrWhiteSpace(username))
                return null;
            return $"https://ble.ir/{username}?start=p{invoicePayload}";
        }
        catch (DomainException)
        {
            return null;
        }
    }

    public async Task<IReadOnlyList<BaleUpdateDto>> GetUpdatesAsync(
        string botToken,
        int offset,
        CancellationToken cancellationToken)
    {
        if (!IsBotTokenValue(botToken))
            return [];

        try
        {
            var raw = await PostAsync<JsonElement>(
                "getUpdates",
                new { offset, timeout = 0, limit = 100 },
                botToken,
                cancellationToken);
            return ParseUpdates(raw);
        }
        catch (DomainException)
        {
            try
            {
                var raw = await GetAsync<JsonElement>("getUpdates", botToken, cancellationToken);
                return ParseUpdates(raw);
            }
            catch (DomainException)
            {
                return [];
            }
        }
    }

    public async Task DeleteWebhookAsync(string botToken, CancellationToken cancellationToken)
    {
        if (!IsBotTokenValue(botToken))
            return;

        try
        {
            await PostAsync<JsonElement>("deleteWebhook", new { }, botToken, cancellationToken);
        }
        catch (DomainException)
        {
            try
            {
                await GetAsync<JsonElement>("deleteWebhook", botToken, cancellationToken);
            }
            catch (DomainException)
            {
            }
        }
    }

    private static string RequireBotToken(string? token)
    {
        if (!IsBotTokenValue(token))
            throw new DomainException("party.bale.bot.required", "توکن بازوی بله طرف قرارداد ثبت نشده است.");
        return token!.Trim();
    }

    private static string RequireProviderToken(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
            throw new DomainException("party.bale.wallet.required", "توکن کیف‌پول بله طرف قرارداد ثبت نشده است.");
        return token.Trim();
    }

    private static bool IsTestProviderValue(string? token)
        => !string.IsNullOrWhiteSpace(token)
           && (token.StartsWith("WALLET-TEST", StringComparison.OrdinalIgnoreCase)
               || token.StartsWith(TestInvoicePrefix, StringComparison.Ordinal));

    private static bool IsBotTokenValue(string? token)
        => !string.IsNullOrWhiteSpace(token)
           && token.Contains(':')
           && !token.StartsWith("WALLET-", StringComparison.OrdinalIgnoreCase);

    private string MethodUrl(string method, string botToken)
    {
        var baseUrl = (configuration["Bale:ApiBaseUrl"] ?? "https://tapi.bale.ai").TrimEnd('/');
        return $"{baseUrl}/bot{botToken}/{method}";
    }

    private async Task<T> PostAsync<T>(string method, object body, string botToken, CancellationToken cancellationToken)
    {
        HttpResponseMessage response;
        try
        {
            response = await http.PostAsJsonAsync(MethodUrl(method, botToken), body, Json, cancellationToken);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new DomainException("bale.unavailable", "سرویس پرداخت بله در دسترس نیست.");
        }
        catch (HttpRequestException)
        {
            throw new DomainException("bale.unavailable", "سرویس پرداخت بله در دسترس نیست.");
        }

        using (response)
        {
            BaleApiEnvelope<T>? envelope;
            try
            {
                envelope = await response.Content.ReadFromJsonAsync<BaleApiEnvelope<T>>(Json, cancellationToken);
            }
            catch (JsonException)
            {
                throw new DomainException("bale.response.invalid", "پاسخ بله نامعتبر است.");
            }

            if (envelope is null)
                throw new DomainException("bale.response.invalid", "پاسخ بله نامعتبر است.");
            if (!envelope.Ok)
                throw new DomainException("bale.request.failed", envelope.Description ?? "درخواست بله ناموفق بود.");
            if (typeof(T) == typeof(JsonElement))
                return envelope.Result!;
            if (envelope.Result is null)
                throw new DomainException("bale.response.invalid", "نتیجه بله خالی است.");
            return envelope.Result;
        }
    }

    private async Task<T> GetAsync<T>(string method, string botToken, CancellationToken cancellationToken)
    {
        HttpResponseMessage response;
        try
        {
            response = await http.GetAsync(MethodUrl(method, botToken), cancellationToken);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new DomainException("bale.unavailable", "سرویس پرداخت بله در دسترس نیست.");
        }
        catch (HttpRequestException)
        {
            throw new DomainException("bale.unavailable", "سرویس پرداخت بله در دسترس نیست.");
        }

        using (response)
        {
            var envelope = await response.Content.ReadFromJsonAsync<BaleApiEnvelope<T>>(Json, cancellationToken)
                ?? throw new DomainException("bale.response.invalid", "پاسخ بله نامعتبر است.");
            if (!envelope.Ok || envelope.Result is null)
                throw new DomainException("bale.request.failed", envelope.Description ?? "درخواست بله ناموفق بود.");
            return envelope.Result;
        }
    }

    private static IReadOnlyList<BaleUpdateDto> ParseUpdates(JsonElement raw)
    {
        if (raw.ValueKind != JsonValueKind.Array)
            return [];
        return JsonSerializer.Deserialize<List<BaleUpdateDto>>(raw.GetRawText(), Json) ?? [];
    }

    private static BaleTransaction ParseTransaction(JsonElement raw)
    {
        var id = raw.TryGetProperty("id", out var idEl) ? idEl.GetString() : null;
        var status = raw.TryGetProperty("status", out var statusEl) ? statusEl.GetString() : null;
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(status))
            throw new DomainException("bale.transaction.invalid", "اطلاعات تراکنش بله نامعتبر است.");

        long userId = 0;
        if (raw.TryGetProperty("userID", out var userEl) || raw.TryGetProperty("user_id", out userEl))
            userEl.TryGetInt64(out userId);

        var amount = 0;
        if (raw.TryGetProperty("amount", out var amountEl))
            amountEl.TryGetInt32(out amount);

        long createdAt = 0;
        if (raw.TryGetProperty("createdAt", out var createdEl) || raw.TryGetProperty("created_at", out createdEl))
            createdEl.TryGetInt64(out createdAt);

        return new BaleTransaction(id, status, userId, amount, createdAt);
    }

    private async Task<string?> GetBotUsernameAsync(string botToken, CancellationToken cancellationToken)
    {
        if (BotUsernames.TryGetValue(botToken, out var cached))
            return cached;
        try
        {
            BaleGetMeResult? me;
            try
            {
                me = await PostAsync<BaleGetMeResult>("getMe", new { }, botToken, cancellationToken);
            }
            catch (DomainException)
            {
                me = await GetAsync<BaleGetMeResult>("getMe", botToken, cancellationToken);
            }
            var username = me.Username?.Trim().TrimStart('@');
            if (string.IsNullOrWhiteSpace(username))
                return null;
            BotUsernames[botToken] = username;
            return username;
        }
        catch (DomainException)
        {
            return null;
        }
    }

    private sealed class BaleGetMeResult
    {
        public long Id { get; set; }
        public string? Username { get; set; }

        [JsonPropertyName("is_bot")]
        public bool IsBot { get; set; }
    }

    private sealed class BaleApiEnvelope<T>
    {
        public bool Ok { get; set; }
        public T? Result { get; set; }
        public string? Description { get; set; }

        [JsonPropertyName("error_code")]
        public int? ErrorCode { get; set; }
    }
}
