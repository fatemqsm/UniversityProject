using ContractPlatform.Application.Features.Payments.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Payments.Commands.CreateContractPayment;

public sealed record CreateContractPaymentCommand(
    Guid ContractId,
    int AmountRial,
    string? BaleBotToken,
    string? BaleWalletId) : IRequest<BaseResult<ContractPaymentDto>>;
