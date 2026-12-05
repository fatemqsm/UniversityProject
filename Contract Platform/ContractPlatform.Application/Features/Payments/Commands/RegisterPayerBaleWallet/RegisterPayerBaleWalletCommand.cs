using ContractPlatform.Application.Features.Payments.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Payments.Commands.RegisterPayerBaleWallet;

/// <param name="ContractId">شناسهٔ قرارداد.</param>
/// <param name="BaleWalletId">شناسهٔ کیف پول بله.</param>
public sealed record RegisterPayerBaleWalletCommand(
    Guid ContractId,
    string BaleWalletId) : IRequest<BaseResult<ContractPaymentDto>>;
