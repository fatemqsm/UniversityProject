using ContractPlatform.Application.Features.Tenants.Dtos;
using FluentValidation;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Tenants.Commands.DeactivateTenant;

/// <param name="TenantId">شناسهٔ سازمان.</param>
public sealed record DeactivateTenantCommand(Guid TenantId) : IRequest<BaseResult<TenantDto>>;

public sealed class DeactivateTenantCommandValidator : AbstractValidator<DeactivateTenantCommand>
{
    public DeactivateTenantCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
    }
}
