using ContractPlatform.Application.Features.Tenants.Dtos;
using FluentValidation;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Tenants.Commands.UpdateTenant;

/// <param name="TenantId">شناسهٔ سازمان.</param>
/// <param name="Name">نام رکورد.</param>
public sealed record UpdateTenantCommand(Guid TenantId, string Name) : IRequest<BaseResult<TenantDto>>;

public sealed class UpdateTenantCommandValidator : AbstractValidator<UpdateTenantCommand>
{
    public UpdateTenantCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}
