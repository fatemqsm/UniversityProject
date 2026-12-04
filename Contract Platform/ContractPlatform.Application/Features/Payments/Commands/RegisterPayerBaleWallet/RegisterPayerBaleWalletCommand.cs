using ContractPlatform.Application.Features.Payments.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Payments.Commands.RegisterPayerBaleWallet;

public sealed record RegisterPayerBaleWalletCommand(
    Guid ContractId,
    string BaleWalletId) : IRequest<BaseResult<ContractPaymentDto>>;
