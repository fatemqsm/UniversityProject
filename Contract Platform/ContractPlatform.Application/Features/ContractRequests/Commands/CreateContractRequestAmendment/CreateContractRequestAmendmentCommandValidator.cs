using FluentValidation;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.CreateContractRequestAmendment;

public sealed class CreateContractRequestAmendmentCommandValidator : AbstractValidator<CreateContractRequestAmendmentCommand>
{
    public CreateContractRequestAmendmentCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ContentHtml).MaximumLength(500_000);
        RuleFor(x => x.ChangeSummary).MaximumLength(500);
    }
}
