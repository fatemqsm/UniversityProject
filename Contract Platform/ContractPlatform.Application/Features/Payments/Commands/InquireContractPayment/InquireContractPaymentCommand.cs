using ContractPlatform.Application.Features.Payments.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Payments.Commands.InquireContractPayment;

public sealed record InquireContractPaymentCommand(Guid ContractId) : IRequest<BaseResult<ContractPaymentDto>>;
