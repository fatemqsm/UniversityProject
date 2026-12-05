using ContractPlatform.Application.Features.PartyTypes.Dtos;
using FluentValidation;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.PartyTypes.Commands.ActivatePartyType;

/// <param name="TenantId">شناسهٔ سازمان.</param>
/// <param name="PartyTypeId">شناسهٔ نوع طرف قرارداد.</param>
public sealed record ActivatePartyTypeCommand(Guid TenantId, int PartyTypeId) : IRequest<BaseResult<PartyTypeDto>>;

public sealed class ActivatePartyTypeCommandValidator : AbstractValidator<ActivatePartyTypeCommand>
{
    public ActivatePartyTypeCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.PartyTypeId).GreaterThan(0);
    }
}
