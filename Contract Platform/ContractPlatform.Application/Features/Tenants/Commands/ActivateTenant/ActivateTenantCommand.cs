using ContractPlatform.Application.Features.Tenants.Dtos;
using FluentValidation;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Tenants.Commands.ActivateTenant;

/// <param name="TenantId">شناسهٔ سازمان.</param>
public sealed record ActivateTenantCommand(Guid TenantId) : IRequest<BaseResult<TenantDto>>;

public sealed class ActivateTenantCommandValidator : AbstractValidator<ActivateTenantCommand>
{
    public ActivateTenantCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
    }
}
