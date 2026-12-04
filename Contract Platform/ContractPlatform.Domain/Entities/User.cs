using ContractPlatform.Domain.Common;

namespace ContractPlatform.Domain.Entities;

// The tenant is always the party's (User → Party → Tenant). A platform user has neither and
// administers the platform through System.* permissions.
public sealed class User : Entity
{
    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;

    // The person's own name; the organization name is Party.Name.
    public string DisplayName { get; private set; } = string.Empty;

    public bool IsActive { get; private set; }

    // Bumped whenever the user's effective access changes (permissions, active status);
    // also the optimistic-concurrency token for permission updates.
    public int PermissionsVersion { get; private set; }

    // Set at SSO sign-up until the user chooses a password.
    public bool PasswordSetupPending { get; private set; }

    // Required for tenant users, null for platform users. Never reassigned.
    public Guid? PartyId { get; private set; }
    public Party? Party { get; private set; }

    private readonly List<UserPermission> _permissions = [];
    public IReadOnlyCollection<UserPermission> Permissions => _permissions.AsReadOnly();

    private User() { }

    public bool IsPlatformUser => PartyId is null;

    // Tenant user of a party.
    public static User Create(
        Party party,
        string username,
        string email,
        string passwordHash,
        string displayName)
    {
        ArgumentNullException.ThrowIfNull(party);
        ValidateIdentity(username, displayName, passwordHash);

        var user = new User
        {
            Id = Guid.NewGuid(),
            PartyId = party.Id,
            Party = party,
            Username = NormalizeUsername(username),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHash,
            DisplayName = displayName.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        party.AddUser(user);
        return user;
    }

    // Party-less platform user (bootstrap administrator).
    public static User CreatePlatformUser(
        string username,
        string email,
        string passwordHash,
        string displayName)
    {
        ValidateIdentity(username, displayName, passwordHash);

        return new User
        {
            Id = Guid.NewGuid(),
            Username = NormalizeUsername(username),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHash,
            DisplayName = displayName.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    // Makes the user hold exactly these permissions. Unchanged grants keep their row (and history);
    // existing rows must have Permission loaded. System permissions belong to platform users only.
    public void ReplacePermissions(IReadOnlyList<Permission> permissions, Guid? grantedByUserId)
    {
        foreach (var permission in permissions)
        {
            var scope = PermissionCatalog.Find(permission.Code)?.Scope
                ?? throw new DomainException("permission.unknown", $"دسترسی «{permission.Code}» در فهرست دسترسی‌ها نیست.");
            if ((scope == PermissionScope.System) != IsPlatformUser)
                throw new DomainException(
                    "permission.scope.invalid",
                    IsPlatformUser
                        ? "به کاربر مدیریت سامانه فقط دسترسی‌های سامانه داده می‌شود."
                        : "دسترسی‌های سامانه به کاربران سازمان داده نمی‌شود.");
        }

        var removed = _permissions
            .Where(up => !permissions.Any(p => SameCode(p, up.Permission)))
            .ToList();
        var added = permissions
            .Where(p => !_permissions.Any(up => SameCode(p, up.Permission)))
            .DistinctBy(p => p.Code, StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (removed.Count == 0 && added.Count == 0)
            return;

        foreach (var row in removed)
            _permissions.Remove(row);
        foreach (var permission in added)
            _permissions.Add(UserPermission.Assign(Id, permission, grantedByUserId));
        AccessChanged();
    }

    public void RequirePasswordSetup()
    {
        PasswordSetupPending = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void CompletePasswordSetup(string passwordHash)
    {
        if (!PasswordSetupPending)
            throw new DomainException("user.password.setup.done", "رمز عبور این حساب قبلاً تعیین شده است.");

        SetPasswordHash(passwordHash);
        PasswordSetupPending = false;
    }

    public void ChangeDisplayName(string displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            throw new DomainException("user.name.required", "نام کاربر الزامی است.");

        var trimmed = displayName.Trim();
        if (DisplayName == trimmed)
            return;

        DisplayName = trimmed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangeUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new DomainException("user.username.required", "نام کاربری الزامی است.");

        var normalized = NormalizeUsername(username);
        if (Username == normalized)
            return;

        Username = normalized;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("user.email.required", "ایمیل کاربر الزامی است.");

        var normalized = email.Trim().ToLowerInvariant();
        if (Email == normalized)
            return;

        Email = normalized;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        if (IsActive)
            return;

        IsActive = true;
        AccessChanged();
    }

    public void Deactivate()
    {
        if (!IsActive)
            return;

        IsActive = false;
        AccessChanged();
    }

    public bool HasPermission(string code)
        => _permissions.Any(p => p.Permission.Code.Equals(code, StringComparison.OrdinalIgnoreCase));

    private void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("user.password.required", "رمز عبور کاربر الزامی است.");

        PasswordHash = passwordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    private void AccessChanged()
    {
        PermissionsVersion++;
        UpdatedAt = DateTime.UtcNow;
    }

    private static bool SameCode(Permission a, Permission b)
        => a.Code.Equals(b.Code, StringComparison.OrdinalIgnoreCase);

    private static void ValidateIdentity(string username, string displayName, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new DomainException("user.username.required", "نام کاربری الزامی است.");
        if (string.IsNullOrWhiteSpace(displayName))
            throw new DomainException("user.name.required", "نام کاربر الزامی است.");
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("user.password.required", "رمز عبور کاربر الزامی است.");
    }

    internal static string NormalizeUsername(string username)
        => username.Trim().ToLowerInvariant();
}
