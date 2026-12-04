using FluentValidation;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.SelectContractRequestTemplate;

public sealed class SelectContractRequestTemplateCommandValidator
    : AbstractValidator<SelectContractRequestTemplateCommand>
{
    public SelectContractRequestTemplateCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.TemplateId).NotEmpty();
        // payment part
        // RuleFor(x => x.RequiresPayment)
        //     .NotNull()
        //     .WithMessage("وضعیت پرداخت قرارداد را مشخص کنید.");
        // RuleFor(x => x.PaymentResponsibility)
        //     .Must(value => value is null
        //         or PaymentResponsibility.Requester
        //         or PaymentResponsibility.TargetParty)
        //     .WithMessage("مسئولیت پرداخت نامعتبر است.");
    }
}
