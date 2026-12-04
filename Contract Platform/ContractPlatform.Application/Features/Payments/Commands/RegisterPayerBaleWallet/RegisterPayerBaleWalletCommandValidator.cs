using FluentValidation;

namespace ContractPlatform.Application.Features.Payments.Commands.RegisterPayerBaleWallet;

public sealed class RegisterPayerBaleWalletCommandValidator : AbstractValidator<RegisterPayerBaleWalletCommand>
{
    public RegisterPayerBaleWalletCommandValidator()
    {
        RuleFor(x => x.ContractId).NotEmpty();
        RuleFor(x => x.BaleWalletId).NotEmpty().MaximumLength(100);
    }
}
