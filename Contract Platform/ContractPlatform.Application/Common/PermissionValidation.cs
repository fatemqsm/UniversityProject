using System.Text.RegularExpressions;
using FluentValidation;

namespace ContractPlatform.Application.Common;

public static partial class PermissionValidation
{
    // Shape only: required (an omitted list is not "no permissions"), bounded, distinct, well-formed.
    // Whether each code exists and may be granted is checked by UserAdministration.ResolveGrant.
    public static IRuleBuilderOptions<T, IReadOnlyList<string>> PermissionCodeList<T>(
        this IRuleBuilder<T, IReadOnlyList<string>> rule)
        => rule
            .NotNull().WithMessage("فهرست دسترسی‌ها الزامی است.")
            .Must(codes => codes is null || codes.Count <= 100).WithMessage("تعداد دسترسی‌ها بیش از حد مجاز است.")
            .Must(codes => codes is null || codes.All(c => c is not null && CodePattern().IsMatch(c)))
                .WithMessage("شناسه دسترسی نامعتبر است.")
            .Must(codes => codes is null || codes.Distinct(StringComparer.OrdinalIgnoreCase).Count() == codes.Count)
                .WithMessage("دسترسی تکراری در فهرست وجود دارد.");

    [GeneratedRegex(@"^[A-Z][A-Za-z]*(\.[A-Z][A-Za-z]*)+$")]
    private static partial Regex CodePattern();
}
