using FluentValidation;

namespace ContractPlatform.Application.Features.Parties.Commands.RegisterPartyBaleWallet;

public sealed class RegisterPartyBaleWalletCommandValidator : AbstractValidator<RegisterPartyBaleWalletCommand>
{
    public RegisterPartyBaleWalletCommandValidator()
    {
        RuleFor(x => x.BaleBotToken).NotEmpty().MaximumLength(100);
        RuleFor(x => x.BaleWalletId).NotEmpty().MaximumLength(100);
    }
}
