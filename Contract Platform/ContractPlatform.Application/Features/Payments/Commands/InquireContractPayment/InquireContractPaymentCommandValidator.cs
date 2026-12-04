using FluentValidation;

namespace ContractPlatform.Application.Features.Payments.Commands.InquireContractPayment;

public sealed class InquireContractPaymentCommandValidator : AbstractValidator<InquireContractPaymentCommand>
{
    public InquireContractPaymentCommandValidator()
    {
        RuleFor(x => x.ContractId).NotEmpty();
    }
}
