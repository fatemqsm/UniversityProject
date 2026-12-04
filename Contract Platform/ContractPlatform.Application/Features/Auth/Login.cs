using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Domain.Entities;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.Auth;

public sealed record LoginCommand(string Username, string Password) : IRequest<BaseResult<LoginResponse>>;

// Identity only; the app loads permissions and its menu from GET auth/me/permissions.
// PartyTypeName is the user's display label (null for a platform user).
public sealed record LoginResponse(
    string AccessToken,
    Guid UserId,
    Guid TenantId,
    Guid? PartyId,
    string DisplayName,
    string Email,
    IReadOnlyList<Guid> PartyIds,
    bool IsPlatformUser,
    string? PartyTypeName);

public sealed class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Password).NotEmpty();
    }
}

public sealed class LoginHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwt) : IRequestHandler<LoginCommand, BaseResult<LoginResponse>>
{
    public async Task<BaseResult<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await users.GetByUsernameAsync(request.Username.Trim(), cancellationToken);
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAppException("نام کاربری یا رمز عبور نادرست است.");
        if (!LoginResponses.CanSignIn(user))
            throw new UnauthorizedAppException("حساب کاربری یا سازمان آن غیرفعال است.");

        return BaseResult.Ok(LoginResponses.For(user, jwt));
    }
}

internal static class LoginResponses
{
    // The user, its party and its tenant must all be active (CurrentUserMiddleware checks the same).
    // Party, Party.Tenant and Party.PartyType must be loaded (UserRepository.WithLoginIncludes).
    public static bool CanSignIn(User user)
        => user.IsActive && (user.Party is null || (user.Party.IsActive && user.Party.Tenant.IsActive));

    public static LoginResponse For(User user, IJwtTokenService jwt)
    {
        var partyId = user.Party?.Id;
        return new LoginResponse(
            jwt.CreateToken(user),
            user.Id,
            user.Party?.TenantId ?? Guid.Empty,
            partyId,
            user.DisplayName,
            user.Email,
            partyId is Guid id ? [id] : [],
            user.IsPlatformUser,
            user.Party?.PartyType.Name);
    }
}
