using FluentValidation;
using MediatR;

namespace ContractPlatform.Application.Features.PartyTypeContractRules.Commands.DeletePartyTypeContractRule;

public sealed record DeletePartyTypeContractRuleCommand(Guid TenantId, int Id) : IRequest;

public sealed class DeletePartyTypeContractRuleCommandValidator : AbstractValidator<DeletePartyTypeContractRuleCommand>
{
    public DeletePartyTypeContractRuleCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
