using ContractPlatform.Application.Features.Users.Dtos;
using FluentValidation;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Users.Commands.DeactivateUser;

/// <param name="UserId">شناسهٔ کاربر.</param>
public sealed record DeactivateUserCommand(Guid UserId) : IRequest<BaseResult<AdminUserDto>>;

public sealed class DeactivateUserCommandValidator : AbstractValidator<DeactivateUserCommand>
{
    public DeactivateUserCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
