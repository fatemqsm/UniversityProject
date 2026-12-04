using MediatR;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using ContractPlatform.Domain.Enums;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.SelectContractRequestTemplate;

public sealed record SelectContractRequestTemplateCommand(
    Guid Id,
    Guid TemplateId,
    bool? RequiresPayment,
    PaymentResponsibility? PaymentResponsibility = null)
    : IRequest<BaseResult<ContractRequestWizardDto>>;
