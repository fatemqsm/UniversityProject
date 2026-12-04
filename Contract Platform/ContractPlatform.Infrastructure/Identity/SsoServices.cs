using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using ContractPlatform.Application.Abstractions;
using ContractPlatform.Domain.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ContractPlatform.Infrastructure.Identity;

public sealed class SsoValidationClient(HttpClient http, IConfiguration configuration) : ISsoValidationClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task<SsoUserDto> ValidateCodeAsync(string code, CancellationToken cancellationToken)
    {
        var baseUrl = configuration["SEPID_SSO_BASE_URL"]
            ?? configuration["Sepid:SsoBaseUrl"]
            ?? throw new InvalidOperationException("SEPID_SSO_BASE_URL is missing.");


        var url = $"{baseUrl.TrimEnd('/')}/api/Sso/validate";
        HttpResponseMessage response;
        try
        {
            response = await http.PostAsJsonAsync(
                url,
                new { code },
                JsonOptions,
                cancellationToken);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new DomainException("sso.unavailable", "سرویس ورود یکپارچه در دسترس نیست.");
        }
        catch (HttpRequestException)
        {
            throw new DomainException("sso.unavailable", "سرویس ورود یکپارچه در دسترس نیست.");
        }

        using (response)
        {
            if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized
                or HttpStatusCode.Forbidden or HttpStatusCode.NotFound or HttpStatusCode.Gone)
            {
                throw new DomainException("sso.code.invalid", "کد ورود یکپارچه نامعتبر یا منقضی است.");
            }

            if (response.StatusCode is HttpStatusCode.RequestTimeout or HttpStatusCode.BadGateway
                or HttpStatusCode.ServiceUnavailable or HttpStatusCode.GatewayTimeout
                || (int)response.StatusCode >= 500)
            {
                throw new DomainException("sso.unavailable", "سرویس ورود یکپارچه در دسترس نیست.");
            }

            if (!response.IsSuccessStatusCode)
                throw new DomainException("sso.code.invalid", "کد ورود یکپارچه نامعتبر یا منقضی است.");

            SsoUserDto? dto;
            try
            {
                dto = await response.Content.ReadFromJsonAsync<SsoUserDto>(JsonOptions, cancellationToken);
            }
            catch (JsonException)
            {
                throw new DomainException("sso.user.invalid", "اطلاعات کاربر برگشتی از سرویس ورود یکپارچه نامعتبر است.");
            }

            return dto ?? throw new DomainException("sso.user.invalid", "اطلاعات کاربر برگشتی از سرویس ورود یکپارچه نامعتبر است.");
        }
    }
}

//public sealed class SsoSetupTokenService(IConfiguration configuration) : ISsoSetupTokenService
//{
//    public const string Audience = "ContractPlatform.SsoSetup";
//    public const string TokenUse = "sso_setup";

//    public string Create(SsoSetupPayload payload)
//    {
//        var key = configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is missing.");
//        var issuer = configuration["Jwt:Issuer"] ?? "ContractPlatform";

//        var claims = new List<System.Security.Claims.Claim>
//        {
//            new("token_use", TokenUse),
//            new("tenant_id", payload.TenantId.ToString()),
//            new("local_user_id", payload.LocalUserId.ToString()),
//            new("sso_user_id", payload.SsoUserId.ToString()),
//            new("username", payload.Username)
//        };
//        if (!string.IsNullOrWhiteSpace(payload.FirstName))
//            claims.Add(new("first_name", payload.FirstName));
//        if (!string.IsNullOrWhiteSpace(payload.LastName))
//            claims.Add(new("last_name", payload.LastName));
//        if (!string.IsNullOrWhiteSpace(payload.NationalCode))
//            claims.Add(new("national_code", payload.NationalCode));
//        if (!string.IsNullOrWhiteSpace(payload.MobileNo))
//            claims.Add(new("mobile_no", payload.MobileNo));
//        if (!string.IsNullOrWhiteSpace(payload.OwnerType))
//            claims.Add(new("owner_type", payload.OwnerType));
//        if (payload.OwnerNationalId is not null)
//            claims.Add(new("owner_national_id", payload.OwnerNationalId.Value.ToString()));
//        if (!string.IsNullOrWhiteSpace(payload.LegalKind))
//            claims.Add(new("legal_kind", payload.LegalKind));
//        if (!string.IsNullOrWhiteSpace(payload.MedicalCenterKind))
//            claims.Add(new("medical_center_kind", payload.MedicalCenterKind));
//        if (payload.MedicalCenterKinds is { Count: > 0 })
//            claims.Add(new("medical_center_kinds", string.Join(",", payload.MedicalCenterKinds)));
//        if (!string.IsNullOrWhiteSpace(payload.SiamCode))
//            claims.Add(new("siam_code", payload.SiamCode));

//        var token = new JwtSecurityToken(
//            issuer,
//            Audience,
//            claims,
//            expires: DateTime.UtcNow.AddMinutes(15),
//            signingCredentials: new SigningCredentials(
//                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
//                SecurityAlgorithms.HmacSha256));

//        return new JwtSecurityTokenHandler().WriteToken(token);
//    }

//    public SsoSetupPayload Read(string token)
//    {
//        var key = configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is missing.");
//        var issuer = configuration["Jwt:Issuer"] ?? "ContractPlatform";
//        var handler = new JwtSecurityTokenHandler();

//        try
//        {
//            var principal = handler.ValidateToken(token, new TokenValidationParameters
//            {
//                ValidateIssuer = true,
//                ValidateAudience = true,
//                ValidateIssuerSigningKey = true,
//                ValidateLifetime = true,
//                ValidIssuer = issuer,
//                ValidAudience = Audience,
//                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
//                ClockSkew = TimeSpan.FromMinutes(1)
//            }, out _);

//            if (principal.FindFirst("token_use")?.Value != TokenUse)
//                throw new DomainException("sso.setup.invalid", "نشانه تنظیم حساب نامعتبر است.");

//            var tenantId = Guid.Parse(principal.FindFirst("tenant_id")!.Value);
//            if (!Guid.TryParse(principal.FindFirst("local_user_id")?.Value, out var localUserId) || localUserId == Guid.Empty)
//                throw new DomainException("sso.setup.invalid", "نشانه تنظیم حساب نامعتبر است.");
//            var ssoUserId = int.Parse(principal.FindFirst("sso_user_id")!.Value);
//            var username = principal.FindFirst("username")?.Value
//                ?? throw new DomainException("sso.setup.invalid", "نشانه تنظیم حساب نامعتبر است.");
//            long? ownerNationalId = long.TryParse(principal.FindFirst("owner_national_id")?.Value, out var ownerId)
//                ? ownerId
//                : null;
//            var medicalCenterKinds = principal.FindFirst("medical_center_kinds")?.Value?
//                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

//            return new SsoSetupPayload(
//                tenantId,
//                localUserId,
//                ssoUserId,
//                username,
//                principal.FindFirst("first_name")?.Value,
//                principal.FindFirst("last_name")?.Value,
//                principal.FindFirst("national_code")?.Value,
//                principal.FindFirst("mobile_no")?.Value,
//                principal.FindFirst("owner_type")?.Value,
//                ownerNationalId,
//                principal.FindFirst("legal_kind")?.Value,
//                principal.FindFirst("medical_center_kind")?.Value,
//                medicalCenterKinds,
//                principal.FindFirst("siam_code")?.Value);
//        }
//        catch (DomainException)
//        {
//            throw;
//        }
//        catch (SecurityTokenExpiredException)
//        {
//            throw new DomainException("sso.setup.expired", "مهلت تعیین رمز عبور به پایان رسیده است. دوباره از سامانه مبدأ وارد شوید.");
//        }
//        catch (Exception)
//        {
//            throw new DomainException("sso.setup.invalid", "نشانه تنظیم حساب نامعتبر است.");
//        }
//    }
//}
