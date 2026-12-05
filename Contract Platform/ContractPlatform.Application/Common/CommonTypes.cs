namespace ContractPlatform.Application.Common;

/// <summary>
/// Standard API success envelope. On success <see cref="Code"/> is 0;
/// <see cref="Result"/> holds paging payload or any other service data.
/// Errors still go through exception middleware (HTTP status + ApiError) unless a handler returns a non-zero code.
/// </summary>
/// <param name="Code">کد نتیجهٔ عملیات. مقدار صفر نشان‌دهندهٔ موفقیت است.</param>
/// <param name="Message">پیام مرتبط با نتیجهٔ عملیات.</param>
/// <param name="Result">دادهٔ نتیجهٔ عملیات.</param>
public sealed record BaseResult<T>(int Code, string Message, T? Result)
{
    public static BaseResult<T> Ok(T result, string message = "عملیات با موفقیت انجام شد.")
        => new(0, message, result);

    public static BaseResult<T> Fail(int code, string message)
        => new(code, message, default);
}

public static class BaseResult
{
    public static BaseResult<T> Ok<T>(T result, string message = "عملیات با موفقیت انجام شد.")
        => BaseResult<T>.Ok(result, message);

    public static BaseResult<T> Fail<T>(int code, string message)
        => BaseResult<T>.Fail(code, message);
}

/// <param name="Items">فهرست موارد بازگشتی.</param>
/// <param name="TotalCount">تعداد کل نتایج منطبق با فیلترها.</param>
/// <param name="Page">شمارهٔ صفحه، از ۱.</param>
/// <param name="PageSize">تعداد موارد هر صفحه.</param>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize);

/// <summary>Fixed envelope for dropdown / autocomplete / lookup (not table paging UX).</summary>
/// <param name="Items">فهرست موارد بازگشتی.</param>
/// <param name="HasMore">وجود نتایج بیشتر پس از موارد بازگشتی.</param>
public sealed record LookupResult<T>(IReadOnlyList<T> Items, bool HasMore);

internal static class ListPaging
{
    public static (int Page, int PageSize) Normalize(int page, int pageSize)
        => (Math.Max(1, page), Math.Clamp(pageSize <= 0 ? 20 : pageSize, 1, 100));

    public static bool IsAscending(string? sortDir)
        => string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase);

    public static int NormalizeTake(int? take, int defaultTake = 20, int maxTake = 50)
        => Math.Clamp(take is > 0 ? take.Value : defaultTake, 1, maxTake);
}

/// <param name="Field">نام فیلد دارای خطا.</param>
/// <param name="Message">پیام مرتبط با نتیجهٔ عملیات.</param>
public sealed record ApiFieldError(string Field, string Message);

/// <param name="Code">کد خطا برای تشخیص نوع آن.</param>
/// <param name="Message">پیام مرتبط با نتیجهٔ عملیات.</param>
/// <param name="TraceId">شناسهٔ رهگیری درخواست برای پیگیری خطا.</param>
/// <param name="Errors">فهرست خطاهای مربوط به فیلدها.</param>
public sealed record ApiError(
    string Code,
    string Message,
    string? TraceId = null,
    IReadOnlyList<ApiFieldError>? Errors = null);

public sealed class NotFoundException : Exception
{
    public string Code { get; } = "not_found";
    public NotFoundException(string message) : base(message) { }
}

public sealed class ForbiddenException : Exception
{
    public string Code { get; } = "forbidden";
    public ForbiddenException(string message) : base(message) { }
}

public sealed class UnauthorizedAppException : Exception
{
    public string Code { get; } = "unauthorized";
    public UnauthorizedAppException(string message) : base(message) { }
}
