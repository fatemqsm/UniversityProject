using ContractPlatform.Application.Features.PartyTypes.Dtos;
using FluentValidation;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.PartyTypes.Commands.DeactivatePartyType;

public sealed record DeactivatePartyTypeCommand(Guid TenantId, int PartyTypeId) : IRequest<BaseResult<PartyTypeDto>>;

public sealed class DeactivatePartyTypeCommandValidator : AbstractValidator<DeactivatePartyTypeCommand>
{
    public DeactivatePartyTypeCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.PartyTypeId).GreaterThan(0);
    }
}
