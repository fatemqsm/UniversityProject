using ContractPlatform.Application.Features.Payments.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Payments.Queries.GetContractPayment;

/// <param name="ContractId">شناسهٔ قرارداد.</param>
public sealed record GetContractPaymentQuery(Guid ContractId) : IRequest<BaseResult<ContractPaymentDto>>;
