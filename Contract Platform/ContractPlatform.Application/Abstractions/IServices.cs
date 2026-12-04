using ContractPlatform.Application.Features.Payments.Dtos;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Application.Abstractions;

public interface IJwtTokenService
{
    string CreateToken(User user);
}

public sealed record SsoUserDto(
    int UserId,
    string? Username,
    string? FirstName,
    string? LastName,
    string? NationalCode,
    string? MobileNo,
    string? OwnerType,
    long? OwnerNationalID,
    string? LegalKind,
    string? MedicalCenterKind,
    IReadOnlyList<string>? MedicalCenterKinds,
    string? SiamCode = null,
    string? MedicalCenterName = null);

public sealed record SsoSetupPayload(
    Guid TenantId,
    Guid LocalUserId,
    int SsoUserId,
    string Username,
    string? FirstName,
    string? LastName,
    string? NationalCode,
    string? MobileNo,
    string? OwnerType,
    long? OwnerNationalId,
    string? LegalKind,
    string? MedicalCenterKind,
    IReadOnlyList<string>? MedicalCenterKinds,
    string? SiamCode);

public interface ISsoValidationClient
{
    Task<SsoUserDto> ValidateCodeAsync(string code, CancellationToken cancellationToken);
}


public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}

public interface IOtpService
{
    string GenerateCode();
    string Hash(string code);
    bool Verify(string code, string hash);
}

public static class PhoneOtpPurposes
{
    public const string ContractSignature = "contract-signature";
}

public interface IPhoneOtpService
{
    Task<DateTime> SendAsync(string phoneNumber, string purpose, CancellationToken cancellationToken);
    Task<DateTime> StoreAndSendAsync(string phoneNumber, string purpose, string code, CancellationToken cancellationToken);
    Task<bool> ValidateAsync(string phoneNumber, string purpose, string otp, CancellationToken cancellationToken);
    Task RemoveAsync(string phoneNumber, string purpose, CancellationToken cancellationToken);
}

public interface IFileStorage
{
    Task<string> SaveAsync(string relativePath, Stream content, CancellationToken cancellationToken);
    Task<string> SaveTextAsync(string relativePath, string content, CancellationToken cancellationToken);
    Task<string> SaveBytesAsync(string relativePath, byte[] content, CancellationToken cancellationToken);
    Task<Stream> OpenReadAsync(string relativePath, CancellationToken cancellationToken);
    Task DeleteAsync(string relativePath, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(string relativePath, CancellationToken cancellationToken);
}

public interface IContractNumberGenerator
{
    Task<string> NextAsync(Guid tenantId, CancellationToken cancellationToken);
}

public interface IAuditLogger
{
    Task WriteAsync(
        AuditAction action,
        AuditEntityType entityType,
        Guid? entityId,
        Guid? contractId = null,
        int? versionNumber = null,
        Enum? previousStatus = null,
        Enum? newStatus = null,
        object? data = null,
        CancellationToken cancellationToken = default);
}

public interface IIdempotencyStore
{
    Task<string?> GetAsync(Guid tenantId, string key, CancellationToken cancellationToken);
    Task SaveAsync(Guid tenantId, string key, string responseJson, CancellationToken cancellationToken);
}

public sealed record BaleLabeledPrice(string Label, int Amount);

public sealed record BaleTransaction(string Id, string Status, long UserId, int Amount, long CreatedAt);

public interface IBaleBotClient
{
    bool IsBotToken(string? token);

    bool IsTestProvider(string? providerToken);

    Task<string> CreateInvoiceLinkAsync(
        string title,
        string description,
        string payload,
        IReadOnlyList<BaleLabeledPrice> prices,
        string botToken,
        string providerToken,
        CancellationToken cancellationToken);

    Task AnswerPreCheckoutQueryAsync(
        string preCheckoutQueryId,
        bool ok,
        string? errorMessage,
        string botToken,
        string providerToken,
        CancellationToken cancellationToken);

    Task<BaleTransaction> InquireTransactionAsync(
        string transactionId,
        string botToken,
        string providerToken,
        CancellationToken cancellationToken);

    Task SendInvoiceAsync(
        long chatId,
        string title,
        string description,
        string payload,
        IReadOnlyList<BaleLabeledPrice> prices,
        string botToken,
        string providerToken,
        CancellationToken cancellationToken);

    Task<string?> CreateBotStartPayUrlAsync(
        string botToken,
        string providerToken,
        string invoicePayload,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<BaleUpdateDto>> GetUpdatesAsync(
        string botToken,
        int offset,
        CancellationToken cancellationToken);

    Task DeleteWebhookAsync(string botToken, CancellationToken cancellationToken);
}
