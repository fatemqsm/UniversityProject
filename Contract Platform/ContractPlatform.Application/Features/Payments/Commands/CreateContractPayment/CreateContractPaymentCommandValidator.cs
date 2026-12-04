using FluentValidation;

namespace ContractPlatform.Application.Features.Payments.Commands.CreateContractPayment;

public sealed class CreateContractPaymentCommandValidator : AbstractValidator<CreateContractPaymentCommand>
{
    public CreateContractPaymentCommandValidator()
    {
        RuleFor(x => x.ContractId).NotEmpty();
        RuleFor(x => x.AmountRial).GreaterThan(0);
        RuleFor(x => x.BaleBotToken)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.BaleBotToken));
        RuleFor(x => x.BaleWalletId)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.BaleWalletId));
    }
}
