using System.Security.Cryptography;
using System.Text;
using ContractPlatform.Application.Abstractions;

namespace ContractPlatform.Infrastructure.Identity;

public sealed class CurrentUser : ICurrentUser, ICurrentUserSetter
{
    private HashSet<string> _permissions = new(StringComparer.OrdinalIgnoreCase);

    public Guid UserId { get; private set; }
    public Guid TenantId { get; private set; }
    public IReadOnlyList<Guid> PartyIds { get; private set; } = [];
    public Guid? PartyId => PartyIds.Count > 0 ? PartyIds[0] : null;
    public string? PartyTypeCode { get; private set; }
    public string? Email { get; private set; }
    public string? IpAddress { get; private set; }
    public bool IsAuthenticated { get; private set; }
    public IReadOnlyCollection<string> Permissions => _permissions;

    public bool Has(string permissionCode) => _permissions.Contains(permissionCode);

    public void Set(
        Guid userId,
        Guid tenantId,
        IReadOnlyList<Guid> partyIds,
        string? email,
        string? ipAddress,
        string? partyTypeCode)
    {
        UserId = userId;
        TenantId = tenantId;
        PartyIds = partyIds;
        PartyTypeCode = string.IsNullOrWhiteSpace(partyTypeCode) ? null : partyTypeCode.Trim();
        Email = email;
        IpAddress = ipAddress;
        IsAuthenticated = true;
        _permissions = new(StringComparer.OrdinalIgnoreCase);
    }

    public void SetPermissions(IReadOnlyCollection<string> permissionCodes)
        => _permissions = new(permissionCodes, StringComparer.OrdinalIgnoreCase);
}

public sealed class BcryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, workFactor: 11);

    public bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
}

public sealed class Sha256OtpService : IOtpService
{
    public string GenerateCode() => RandomNumberGenerator.GetInt32(100000, 1000000).ToString("D6");

    public string Hash(string code)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes("cp-otp:" + code));
        return Convert.ToHexString(bytes);
    }

    public bool Verify(string code, string hash)
        => CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(Hash(code)),
            Encoding.UTF8.GetBytes(hash));
}
