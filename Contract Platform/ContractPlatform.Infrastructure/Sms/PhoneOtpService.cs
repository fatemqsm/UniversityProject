using System.Security.Cryptography;
using System.Text;
using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using MassTransit;
using Microsoft.Extensions.Logging;
using pharmacy_common.events.SmsEvents;
using StackExchange.Redis;

namespace ContractPlatform.Infrastructure.Sms;

public sealed class PhoneOtpService(
    IConnectionMultiplexer redis,
    IPublishEndpoint publishEndpoint,
    OtpOptions options,
    ILogger<PhoneOtpService> logger) : IPhoneOtpService
{
    private readonly IDatabase _redis = redis.GetDatabase();

    public async Task<DateTime> SendAsync(string phoneNumber, string purpose, CancellationToken cancellationToken)
    {
        var code = GenerateCode();
        return await StoreAndSendAsync(phoneNumber, purpose, code, cancellationToken);
    }

    public async Task<DateTime> StoreAndSendAsync(
        string phoneNumber,
        string purpose,
        string code,
        CancellationToken cancellationToken)
    {
        var normalizedPhone = NormalizePhone(phoneNumber);
        var normalizedPurpose = NormalizePurpose(purpose);
        if (string.IsNullOrWhiteSpace(code))
            throw new InvalidOperationException("OTP code is required.");

        var ttl = TimeSpan.FromSeconds(options.ExpirationInSeconds);
        var expiresAt = DateTime.UtcNow.Add(ttl);
        var key = BuildKey(normalizedPurpose, normalizedPhone);

        await _redis.StringSetAsync(key, code, ttl);

        try
        {
            var smsEvent = new SmsEvent(
                FormatSms(code),
                [normalizedPhone],
                DateTime.UtcNow,
                Guid.NewGuid().ToString());

            await publishEndpoint.Publish(smsEvent, cancellationToken);
        }
        catch (Exception ex)
        {
            await _redis.KeyDeleteAsync(key);
            logger.LogError(ex, "Failed to publish OTP SMS for purpose {Purpose}.", normalizedPurpose);
            throw;
        }

        logger.LogInformation("OTP SMS published for purpose {Purpose}.", normalizedPurpose);
        return expiresAt;
    }

    public async Task<bool> ValidateAsync(
        string phoneNumber,
        string purpose,
        string otp,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(otp))
            return false;

        var key = BuildKey(NormalizePurpose(purpose), NormalizePhone(phoneNumber));
        var stored = await _redis.StringGetAsync(key);
        if (!stored.HasValue)
            return false;

        var storedValue = stored.ToString();
        if (!FixedTimeEquals(storedValue, otp.Trim()))
            return false;

        await _redis.KeyDeleteAsync(key);
        return true;
    }

    public async Task RemoveAsync(string phoneNumber, string purpose, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var key = BuildKey(NormalizePurpose(purpose), NormalizePhone(phoneNumber));
        await _redis.KeyDeleteAsync(key);
    }

    private string GenerateCode()
    {
        var length = options.Length is >= 4 and <= 10 ? options.Length : 6;
        var min = (int)Math.Pow(10, length - 1);
        var max = (int)Math.Pow(10, length);
        return RandomNumberGenerator.GetInt32(min, max).ToString();
    }

    private string FormatSms(string code)
    {
        var template = "کد تأیید شما: {0}";
        return string.Format(template, code);
    }

    private static string BuildKey(string purpose, string phoneNumber) => $"ContractPlatformOTP:{purpose}:{phoneNumber}";

    private static string NormalizePurpose(string purpose)
    {
        if (string.IsNullOrWhiteSpace(purpose))
            throw new InvalidOperationException("OTP purpose is required.");

        return purpose.Trim().ToLowerInvariant();
    }

    private static string NormalizePhone(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new InvalidOperationException("Phone number is required.");

        var digits = new string(phoneNumber.Where(char.IsDigit).ToArray());
        if (digits.Length == 0)
            throw new InvalidOperationException("Phone number is required.");

        return digits;
    }

    private static bool FixedTimeEquals(string stored, string provided)
    {
        var storedBytes = Encoding.UTF8.GetBytes(stored);
        var providedBytes = Encoding.UTF8.GetBytes(provided);
        if (storedBytes.Length != providedBytes.Length)
            return false;

        return CryptographicOperations.FixedTimeEquals(storedBytes, providedBytes);
    }
}
