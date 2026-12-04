using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Domain.Entities;

// Organization side of a contract. Owns its identity; its users are the people acting for it (at least one).
public sealed class Party : Entity
{
    public Guid TenantId { get; private set; }
    public Tenant Tenant { get; private set; } = null!;
    public string Name { get; private set; } = string.Empty;
    public LegalType LegalType { get; private set; }
    public string? NationalCode { get; private set; }
    public string? NationalId { get; private set; }
    public string? SiamCode { get; private set; }
    public int? SepicUserId { get; private set; }
    public int PartyTypeId { get; private set; }
    public PartyType PartyType { get; private set; } = null!;
    public string? Phone { get; private set; }
    public string? BaleBotToken { get; private set; }
    public string? BaleWalletId { get; private set; }
    public bool IsActive { get; private set; }
    public bool HasBaleBotToken => !string.IsNullOrWhiteSpace(BaleBotToken);
    public bool HasBaleWallet => !string.IsNullOrWhiteSpace(BaleWalletId);
    public bool HasBaleCredentials => HasBaleBotToken && HasBaleWallet;

    private readonly List<User> _users = [];
    public IReadOnlyCollection<User> Users => _users.AsReadOnly();

    private Party() { }

    // Save the party together with its first user (User.Create) in one SaveChanges; a party never exists without a user.
    public static Party Create(
        Guid tenantId,
        string name,
        int partyTypeId,
        LegalType legalType,
        string? phone = null,
        string? nationalCode = null,
        string? nationalId = null,
        string? siamCode = null,
        int? sepicUserId = null)
    {
        if (tenantId == Guid.Empty)
            throw new DomainException("party.tenant.required", "Tenant طرف قرارداد الزامی است.");
        if (partyTypeId <= 0)
            throw new DomainException("party.partytype.required", "نوع طرف قرارداد الزامی است.");

        return new Party
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = RequireName(name),
            LegalType = legalType,
            NationalCode = Normalize(nationalCode),
            NationalId = Normalize(nationalId),
            SiamCode = Normalize(siamCode),
            SepicUserId = sepicUserId,
            PartyTypeId = partyTypeId,
            Phone = phone?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Rename(string name)
    {
        var trimmed = RequireName(name);
        if (Name == trimmed)
            return;

        Name = trimmed;
        UpdatedAt = DateTime.UtcNow;
    }

    internal void AddUser(User user) => _users.Add(user);

    public void SetBaleBotToken(string? token)
    {
        BaleBotToken = Normalize(token);
        if (BaleBotToken is { Length: > 100 })
            throw new DomainException("party.bale.bot.invalid", "توکن بازوی بله نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.");
        if (BaleBotToken is not null && !LooksLikeBotToken(BaleBotToken))
            throw new DomainException("party.bale.bot.invalid", "توکن بازوی بله نامعتبر است.");
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetBaleWalletId(string? walletId)
    {
        BaleWalletId = Normalize(walletId);
        if (BaleWalletId is { Length: > 100 })
            throw new DomainException("party.bale.wallet.invalid", "توکن کیف‌پول بله نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.");
        if (BaleWalletId is not null && !LooksLikeWalletToken(BaleWalletId))
            throw new DomainException("party.bale.wallet.invalid", "توکن کیف‌پول بله نامعتبر است.");
        UpdatedAt = DateTime.UtcNow;
    }

    public string EnsureBaleBotToken(string? token)
        => EnsureToken(
            HasBaleBotToken,
            BaleBotToken,
            token,
            SetBaleBotToken,
            "party.bale.bot.mismatch",
            "توکن بازوی بله این طرف قرارداد قبلاً با مقدار دیگری ثبت شده است.",
            "party.bale.bot.required",
            "توکن بازوی بله طرف قرارداد ثبت نشده است.");

    public string EnsureBaleWallet(string? walletId)
        => EnsureToken(
            HasBaleWallet,
            BaleWalletId,
            walletId,
            SetBaleWalletId,
            "party.bale.wallet.mismatch",
            "توکن کیف‌پول بله این طرف قرارداد قبلاً با مقدار دیگری ثبت شده است.",
            "party.bale.wallet.required",
            "توکن کیف‌پول بله طرف قرارداد ثبت نشده است.");

    public void EnsureBaleCredentials(string? botToken, string? walletId)
    {
        EnsureBaleBotToken(botToken);
        EnsureBaleWallet(walletId);
    }

    public void ReplaceBaleCredentials(string botToken, string walletId)
    {
        SetBaleBotToken(botToken);
        SetBaleWalletId(walletId);
        if (!HasBaleCredentials)
            throw new DomainException("party.bale.credentials.required", "توکن بازو و توکن کیف‌پول بله الزامی هستند.");
    }

    public void SetPhone(string? phone)
    {
        var normalized = Normalize(phone);
        if (normalized is { Length: > 50 })
            throw new DomainException("party.phone.invalid", "شماره تماس نمی‌تواند بیشتر از ۵۰ کاراکتر باشد.");

        Phone = normalized;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangePartyType(int partyTypeId)
    {
        if (partyTypeId <= 0)
            throw new DomainException("party.partytype.required", "نوع طرف قرارداد الزامی است.");
        if (PartyTypeId == partyTypeId)
            return;

        PartyTypeId = partyTypeId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        if (IsActive)
            return;

        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        if (!IsActive)
            return;

        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    private string EnsureToken(
        bool alreadySet,
        string? current,
        string? providedRaw,
        Action<string?> set,
        string mismatchCode,
        string mismatchMessage,
        string requiredCode,
        string requiredMessage)
    {
        var provided = Normalize(providedRaw);
        if (alreadySet)
        {
            if (provided is not null && !string.Equals(current, provided, StringComparison.Ordinal))
                throw new DomainException(mismatchCode, mismatchMessage);
            return current!;
        }

        if (provided is null)
            throw new DomainException(requiredCode, requiredMessage);

        set(provided);
        return provided;
    }

    private static string? Normalize(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string RequireName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("party.name.required", "نام طرف قرارداد الزامی است.");
        return name.Trim();
    }

    private static bool LooksLikeBotToken(string token)
        => token.Contains(':') && !LooksLikeWalletToken(token);

    private static bool LooksLikeWalletToken(string token)
        => token.StartsWith("WALLET-", StringComparison.OrdinalIgnoreCase);
}
