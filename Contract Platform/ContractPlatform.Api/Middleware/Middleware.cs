using System.Text.Json;
using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Contracts;
using ContractPlatform.Domain.Common;
using FluentValidation;

namespace ContractPlatform.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await WriteAsync(context, ex);
        }
    }

    private async Task WriteAsync(HttpContext context, Exception exception)
    {
        var traceId = context.TraceIdentifier;
        IReadOnlyList<ApiFieldError>? errors = null;
        var (status, code, message) = exception switch
        {
            DomainException d => (StatusCodes.Status409Conflict, d.Code, d.Message),
            Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "concurrency",
                "این مورد هم‌زمان تغییر کرده است. صفحه را تازه کنید و دوباره تلاش کنید."),
            DomainOtpException o => (StatusCodes.Status400BadRequest, o.Code, o.Message),
            NotFoundException n => (StatusCodes.Status404NotFound, n.Code, n.Message),
            ForbiddenException f => (StatusCodes.Status403Forbidden, f.Code, f.Message),
            UnauthorizedAppException u => (StatusCodes.Status401Unauthorized, u.Code, u.Message),
            ValidationException v => ValidationFailure(v, out errors),
            _ => (StatusCodes.Status500InternalServerError, "internal_error", "خطای داخلی سرور.")
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Unhandled exception {TraceId}", traceId);
        else
            logger.LogWarning(exception, "Handled exception {Code} {TraceId}", code, traceId);

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(
            new ApiError(code, message, traceId, errors),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }

    private static (int Status, string Code, string Message) ValidationFailure(
        ValidationException exception,
        out IReadOnlyList<ApiFieldError> errors)
    {
        errors = exception.Errors
            .Select(error => new ApiFieldError(error.PropertyName, error.ErrorMessage))
            .ToList();
        var message = string.Join(" ", errors.Select(error => error.Message));
        return (StatusCodes.Status400BadRequest, "validation_error", message);
    }
}

public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    public const string HeaderName = "X-Correlation-Id";

    public async Task Invoke(HttpContext context)
    {
        var correlationId = context.Request.Headers[HeaderName].FirstOrDefault()
                            ?? context.TraceIdentifier;
        context.Response.Headers[HeaderName] = correlationId;
        using (context.RequestServices.GetRequiredService<ILoggerFactory>()
                   .CreateLogger("Correlation")
                   .BeginScope(new Dictionary<string, object> { ["CorrelationId"] = correlationId }))
        {
            await next(context);
        }
    }
}

// The JWT only says who the caller is. Access comes from the database on every request (through the
// Redis cache): an inactive user, party or tenant, or a token that no longer matches the user, gets 401.
public sealed class CurrentUserMiddleware(RequestDelegate next)
{
    public async Task Invoke(
        HttpContext context,
        ICurrentUserSetter setter,
        IPermissionService permissions)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            if (!Guid.TryParse(context.User.FindFirst("sub")?.Value, out var userId)
                || !Guid.TryParse(context.User.FindFirst("tenant_id")?.Value, out var tenantId))
                throw new UnauthorizedAppException("توکن ورود نامعتبر است.");

            var partyIds = context.User.FindAll("party_id")
                .Select(c => Guid.TryParse(c.Value, out var id) ? id : (Guid?)null)
                .Where(id => id is not null)
                .Select(id => id!.Value)
                .Distinct()
                .ToList();
            var partyCode = context.User.FindFirst("party_code")?.Value;
            var email = context.User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Email)?.Value;
            var ip = context.Connection.RemoteIpAddress?.ToString();

            var snapshot = await permissions.GetCachedAsync(userId, context.RequestAborted);
            var tokenMatches = (snapshot.TenantId ?? Guid.Empty) == tenantId
                               && partyIds.SequenceEqual(snapshot.PartyId is Guid p ? [p] : []);
            if (!snapshot.IsActive || !tokenMatches)
                throw new UnauthorizedAppException("حساب کاربری غیرفعال است یا نشست شما معتبر نیست. دوباره وارد شوید.");

            setter.Set(userId, tenantId, partyIds, email, ip, partyCode);
            setter.SetPermissions(snapshot.Codes);
        }

        await next(context);
    }
}
