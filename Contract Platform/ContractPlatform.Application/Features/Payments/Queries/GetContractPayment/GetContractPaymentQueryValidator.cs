using FluentValidation;

namespace ContractPlatform.Application.Features.Payments.Queries.GetContractPayment;

public sealed class GetContractPaymentQueryValidator : AbstractValidator<GetContractPaymentQuery>
{
    public GetContractPaymentQueryValidator()
    {
        RuleFor(x => x.ContractId).NotEmpty();
    }
}
