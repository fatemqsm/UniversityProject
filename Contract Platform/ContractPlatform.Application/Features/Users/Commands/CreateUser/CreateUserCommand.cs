using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Users.Dtos;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.Users.Commands.CreateUser;

/// <param name="TenantId">شناسهٔ سازمان.</param>
/// <param name="DisplayName">نام نمایشی کاربر.</param>
/// <param name="Username">نام کاربری ورود.</param>
/// <param name="Email">نشانی ایمیل.</param>
/// <param name="Password">رمز عبور کاربر.</param>
/// <param name="Permissions">فهرست کدهای مجوز کاربر.</param>
/// <param name="NationalId">شناسه یا کد ملی طرف قرارداد.</param>
/// <param name="Phone">شمارهٔ تماس.</param>
/// <param name="PartyId">شناسهٔ طرف قرارداد.</param>
/// <param name="PartyName">نام طرف قرارداد.</param>
/// <param name="PartyTypeId">شناسهٔ نوع طرف قرارداد.</param>
public sealed record CreateUserCommand(
    Guid TenantId,
    string DisplayName,
    string Username,
    string Email,
    string Password,
    // The complete set to grant; the creator must be allowed to grant each one.
    IReadOnlyList<string> Permissions,
    string? NationalId = null,
    string? Phone = null,
    // Null: create a new party with this user as its first user. Set: add the user to that party.
    Guid? PartyId = null,
    // Used only when PartyId is null. The new party is saved in the same transaction as the user.
    string? PartyName = null,
    int? PartyTypeId = null) : IRequest<BaseResult<AdminUserDto>>;

public sealed class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Username).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(100);
        RuleFor(x => x.Permissions).PermissionCodeList();
        RuleFor(x => x.NationalId).MaximumLength(20);
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(50).When(x => x.PartyId is null);
        RuleFor(x => x.PartyId).NotEqual(Guid.Empty).When(x => x.PartyId is not null);
        RuleFor(x => x.PartyName).NotEmpty().MaximumLength(200).When(x => x.PartyId is null);
        RuleFor(x => x.PartyTypeId).NotNull().GreaterThan(0).When(x => x.PartyId is null);
        // Phone, national id, name and type belong to the party; an existing party keeps its own.
        RuleFor(x => x.Phone).Empty().When(x => x.PartyId is not null)
            .WithMessage("شماره تماس متعلق به طرف قرارداد است و هنگام افزودن کاربر به طرف موجود ارسال نمی‌شود.");
        RuleFor(x => x.NationalId).Empty().When(x => x.PartyId is not null)
            .WithMessage("شناسه ملی متعلق به طرف قرارداد است و هنگام افزودن کاربر به طرف موجود ارسال نمی‌شود.");
        RuleFor(x => x.PartyName).Empty().When(x => x.PartyId is not null)
            .WithMessage("نام طرف قرارداد هنگام افزودن کاربر به طرف موجود ارسال نمی‌شود.");
        RuleFor(x => x.PartyTypeId).Null().When(x => x.PartyId is not null)
            .WithMessage("نوع طرف قرارداد هنگام افزودن کاربر به طرف موجود ارسال نمی‌شود.");
    }
}
