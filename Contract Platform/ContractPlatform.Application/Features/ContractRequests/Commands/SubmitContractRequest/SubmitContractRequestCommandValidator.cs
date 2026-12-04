using FluentValidation;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.SubmitContractRequest;

public sealed class SubmitContractRequestCommandValidator : AbstractValidator<SubmitContractRequestCommand>
{
    public SubmitContractRequestCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Comment).MaximumLength(4000);
    }
}
