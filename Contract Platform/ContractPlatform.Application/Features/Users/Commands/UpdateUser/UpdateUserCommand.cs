using ContractPlatform.Application.Features.Users.Dtos;
using FluentValidation;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Users.Commands.UpdateUser;

// The user's own fields only; party fields (name, type, phone) go through UpdatePartyCommand.
/// <param name="UserId">شناسهٔ کاربر.</param>
/// <param name="DisplayName">نام نمایشی کاربر.</param>
/// <param name="Username">نام کاربری ورود.</param>
/// <param name="Email">نشانی ایمیل.</param>
public sealed record UpdateUserCommand(
    Guid UserId,
    string DisplayName,
    string Username,
    string Email) : IRequest<BaseResult<AdminUserDto>>;

public sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Username).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
    }
}
