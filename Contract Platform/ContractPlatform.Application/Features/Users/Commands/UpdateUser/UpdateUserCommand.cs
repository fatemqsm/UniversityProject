using ContractPlatform.Application.Features.Users.Dtos;
using FluentValidation;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Users.Commands.UpdateUser;

// The user's own fields only; party fields (name, type, phone) go through UpdatePartyCommand.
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
