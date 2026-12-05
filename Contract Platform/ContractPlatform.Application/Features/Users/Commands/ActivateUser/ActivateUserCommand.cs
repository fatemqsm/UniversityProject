using ContractPlatform.Application.Features.Users.Dtos;
using FluentValidation;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Users.Commands.ActivateUser;

/// <param name="UserId">شناسهٔ کاربر.</param>
public sealed record ActivateUserCommand(Guid UserId) : IRequest<BaseResult<AdminUserDto>>;

public sealed class ActivateUserCommandValidator : AbstractValidator<ActivateUserCommand>
{
    public ActivateUserCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
