using System.Globalization;
using System.Linq.Expressions;
using System.Text;

namespace ContractPlatform.Application.Common;

public static class SearchText
{
    private static readonly (string From, string To)[] Replacements =
    [
        (" ", ""),
        ("\t", ""),
        ("\n", ""),
        ("\r", ""),
        ("\u00A0", ""),
        ("\u200C", ""),
        ("\u200D", ""),
        ("\u200B", ""),
        ("ـ", ""),
        ("\u064B", ""),
        ("\u064C", ""),
        ("\u064D", ""),
        ("\u064E", ""),
        ("\u064F", ""),
        ("\u0650", ""),
        ("\u0651", ""),
        ("\u0652", ""),
        ("\u0653", ""),
        ("\u0654", ""),
        ("\u0655", ""),
        ("\u0670", ""),
        ("آ", "ا"),
        ("أ", "ا"),
        ("إ", "ا"),
        ("ٱ", "ا"),
        ("ي", "ی"),
        ("ى", "ی"),
        ("ئ", "ی"),
        ("ك", "ک"),
        ("ة", "ه"),
        ("ؤ", "و")
    ];

    private static readonly System.Reflection.MethodInfo ReplaceMethod =
        typeof(string).GetMethod(nameof(string.Replace), [typeof(string), typeof(string)])!;

    private static readonly System.Reflection.MethodInfo ContainsMethod =
        typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;

    private static readonly System.Reflection.MethodInfo TrimMethod =
        typeof(string).GetMethod(nameof(string.Trim), Type.EmptyTypes)!;

    public static string NormalizeForSearch(this string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        var result = value.Trim();
        foreach (var (from, to) in Replacements)
            result = result.Replace(from, to, StringComparison.Ordinal);

        var builder = new StringBuilder(result.Length);
        foreach (var character in result)
        {
            if (char.IsWhiteSpace(character))
                continue;
            var category = char.GetUnicodeCategory(character);
            if (category is UnicodeCategory.NonSpacingMark or UnicodeCategory.Format)
                continue;
            builder.Append(character);
        }

        return builder.ToString();
    }

    public static Expression<Func<T, bool>> ContainsNormalized<T>(
        string term,
        params Expression<Func<T, string?>>[] selectors)
    {
        var parameter = Expression.Parameter(typeof(T), "x");
        Expression? body = null;
        foreach (var selector in selectors)
        {
            var member = new ParameterReplaceVisitor(selector.Parameters[0], parameter).Visit(selector.Body)!;
            var normalized = NormalizeSqlExpression(member);
            var contains = Expression.Call(normalized, ContainsMethod, Expression.Constant(term));
            body = body is null ? contains : Expression.OrElse(body, contains);
        }

        return Expression.Lambda<Func<T, bool>>(body!, parameter);
    }

    private static Expression NormalizeSqlExpression(Expression value)
    {
        Expression current = Expression.Coalesce(value, Expression.Constant(string.Empty));
        current = Expression.Call(current, TrimMethod);
        foreach (var (from, to) in Replacements)
            current = Expression.Call(current, ReplaceMethod, Expression.Constant(from), Expression.Constant(to));
        return current;
    }

    private sealed class ParameterReplaceVisitor(ParameterExpression from, ParameterExpression to) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node)
            => node == from ? to : base.VisitParameter(node);
    }
}
