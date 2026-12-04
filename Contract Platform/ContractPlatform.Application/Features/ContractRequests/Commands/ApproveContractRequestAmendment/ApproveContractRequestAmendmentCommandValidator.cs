using FluentValidation;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.ApproveContractRequestAmendment;

public sealed class ApproveContractRequestAmendmentCommandValidator
    : AbstractValidator<ApproveContractRequestAmendmentCommand>
{
    public ApproveContractRequestAmendmentCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        // payment part
        // RuleFor(x => x.AmountRial)
        //     .GreaterThan(0)
        //     .When(x => x.AmountRial.HasValue);
        // RuleFor(x => x.BaleBotToken)
        //     .MaximumLength(100)
        //     .When(x => !string.IsNullOrWhiteSpace(x.BaleBotToken));
        // RuleFor(x => x.BaleWalletId)
        //     .MaximumLength(100)
        //     .When(x => !string.IsNullOrWhiteSpace(x.BaleWalletId));
    }
}
