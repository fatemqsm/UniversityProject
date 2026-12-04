using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Domain.Entities;

public sealed class Signature : Entity
{
    public Guid ContractId { get; private set; }
    public Contract Contract { get; private set; } = null!;
    public Guid PartyId { get; private set; }
    public Party Party { get; private set; } = null!;
    public Guid? SignedByUserId { get; private set; }
    public User? SignedByUser { get; private set; }
    public SignatureStatus Status { get; private set; }
    public DateTime? SignedAt { get; private set; }
    public string? OtpHash { get; private set; }
    public DateTime? OtpExpiresAt { get; private set; }
    public string? IpAddress { get; private set; }
    /// <summary>
    /// شماره همراه ثبت‌شده در لحظه امضا؛ مستقل از تغییرات بعدی Party.Phone است.
    /// </summary>
    public string? Phone { get; private set; }
    private Signature() { }

    public static Signature Pending(Guid contractId, Guid partyId)
    {
        return new Signature
        {
            Id = Guid.NewGuid(),
            ContractId = contractId,
            PartyId = partyId,
            Status = SignatureStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void SetOtp(string otpHash, DateTime expiresAt)
    {
        if (Status == SignatureStatus.Signed)
            throw new DomainException("signature.already.signed", "این طرف قبلاً امضا کرده است.");
        if (HasValidOtpChallenge)
            throw new DomainException("otp.active", "کد تأیید قبلی هنوز معتبر است. پس از انقضا دوباره درخواست کنید.");

        OtpHash = otpHash;
        OtpExpiresAt = expiresAt;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Complete(Guid userId, string? ipAddress, string? phone)
    {
        if (Status == SignatureStatus.Signed)
            throw new DomainException("signature.already.signed", "این طرف قبلاً امضا کرده است.");
        if (OtpExpiresAt is null || OtpExpiresAt < DateTime.UtcNow)
            throw new DomainException("otp.expired", "کد تأیید منقضی شده است. دوباره درخواست کنید.");

        Status = SignatureStatus.Signed;
        SignedByUserId = userId;
        SignedAt = DateTime.UtcNow;
        IpAddress = ipAddress;
        Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
        OtpHash = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool HasValidOtpChallenge =>
        Status == SignatureStatus.Pending &&
        OtpHash is not null &&
        OtpExpiresAt is not null &&
        OtpExpiresAt > DateTime.UtcNow;
}
