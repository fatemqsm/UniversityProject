using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Users.Dtos;
using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.Users.Commands.UpdateUserPermissions;

// Permissions is the complete desired set; ExpectedVersion is the PermissionsVersion the editor loaded.
public sealed record UpdateUserPermissionsCommand(
    Guid UserId,
    IReadOnlyList<string> Permissions,
    int ExpectedVersion) : IRequest<BaseResult<AdminUserDto>>;

public sealed class UpdateUserPermissionsCommandValidator : AbstractValidator<UpdateUserPermissionsCommand>
{
    public UpdateUserPermissionsCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Permissions).PermissionCodeList();
        RuleFor(x => x.ExpectedVersion).GreaterThanOrEqualTo(0);
    }
}
