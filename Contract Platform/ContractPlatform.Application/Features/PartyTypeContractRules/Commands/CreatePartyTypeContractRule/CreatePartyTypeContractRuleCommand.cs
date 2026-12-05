using ContractPlatform.Application.Features.PartyTypeContractRules.Dtos;
using FluentValidation;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.PartyTypeContractRules.Commands.CreatePartyTypeContractRule;

/// <param name="TenantId">شناسهٔ سازمان.</param>
/// <param name="FromPartyTypeId">شناسهٔ نوع طرف مبدأ.</param>
/// <param name="ToPartyTypeId">شناسهٔ نوع طرف مقصد.</param>
/// <param name="ContractType">نوع قرارداد.</param>
public sealed record CreatePartyTypeContractRuleCommand(Guid TenantId, int FromPartyTypeId, int ToPartyTypeId, string ContractType)
    : IRequest<BaseResult<PartyTypeContractRuleDto>>;

public sealed class CreatePartyTypeContractRuleCommandValidator : AbstractValidator<CreatePartyTypeContractRuleCommand>
{
    public CreatePartyTypeContractRuleCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.FromPartyTypeId).GreaterThan(0);
        RuleFor(x => x.ToPartyTypeId).GreaterThan(0);
        RuleFor(x => x.FromPartyTypeId).NotEqual(x => x.ToPartyTypeId);
        RuleFor(x => x.ContractType).NotEmpty().MaximumLength(100);
    }
}
