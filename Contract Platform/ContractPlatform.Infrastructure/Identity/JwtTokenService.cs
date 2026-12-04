using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ContractPlatform.Application.Abstractions;
using ContractPlatform.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ContractPlatform.Infrastructure.Identity;

public sealed class JwtTokenService(IConfiguration configuration) : IJwtTokenService
{
    public string CreateToken(User user)
    {
        var key = configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is missing.");
        var issuer = configuration["Jwt:Issuer"] ?? "ContractPlatform";
        var audience = configuration["Jwt:Audience"] ?? "ContractPlatform";
        var hours = int.TryParse(configuration["Jwt:ExpiryHours"], out var h) ? h : 12;

        // Identity only: permissions are read from the database on every request, never from the token.
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
            new(JwtRegisteredClaimNames.Email, user.Email),
            // The user's tenant is its party's; Party must be loaded (a platform user has none).
            new("tenant_id", (user.Party?.TenantId ?? Guid.Empty).ToString()),
            new("name", user.DisplayName)
        };
        if (user.Party is not null)
        {
            claims.Add(new Claim("party_id", user.Party.Id.ToString()));
            claims.Add(new Claim("party_code", user.Party.PartyType.Code));
        }
        if (user.Party?.Tenant is { } tenant)
            claims.Add(new Claim("tenant_code", tenant.Code));

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: DateTime.UtcNow.AddHours(hours),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
