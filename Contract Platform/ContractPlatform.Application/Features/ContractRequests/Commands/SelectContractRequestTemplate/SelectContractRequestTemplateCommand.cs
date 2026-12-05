using MediatR;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using ContractPlatform.Domain.Enums;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.SelectContractRequestTemplate;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="TemplateId">شناسهٔ قالب قرارداد.</param>
/// <param name="RequiresPayment">نیاز قرارداد به پرداخت.</param>
/// <param name="PaymentResponsibility">طرف مسئول پرداخت مبلغ قرارداد.</param>
public sealed record SelectContractRequestTemplateCommand(
    Guid Id,
    Guid TemplateId,
    bool? RequiresPayment,
    PaymentResponsibility? PaymentResponsibility = null)
    : IRequest<BaseResult<ContractRequestWizardDto>>;
