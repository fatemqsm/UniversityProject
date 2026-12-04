using FluentValidation;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.CancelContractRequest;

public sealed class CancelContractRequestCommandValidator : AbstractValidator<CancelContractRequestCommand>
{
    public CancelContractRequestCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Reason).MaximumLength(1000);
    }
}
