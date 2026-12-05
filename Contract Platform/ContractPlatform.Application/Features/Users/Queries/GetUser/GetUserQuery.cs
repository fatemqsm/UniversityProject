using ContractPlatform.Application.Features.Users.Dtos;
using FluentValidation;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Users.Queries.GetUser;

/// <param name="UserId">شناسهٔ کاربر.</param>
public sealed record GetUserQuery(Guid UserId) : IRequest<BaseResult<AdminUserDto>>;

public sealed class GetUserQueryValidator : AbstractValidator<GetUserQuery>
{
    public GetUserQueryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
