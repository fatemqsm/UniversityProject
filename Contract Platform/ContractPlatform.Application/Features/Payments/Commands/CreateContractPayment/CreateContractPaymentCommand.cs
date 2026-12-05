using ContractPlatform.Application.Features.Payments.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Payments.Commands.CreateContractPayment;

/// <param name="ContractId">شناسهٔ قرارداد.</param>
/// <param name="AmountRial">مبلغ پرداخت به ریال.</param>
/// <param name="BaleBotToken">توکن ربات بله برای صدور فاکتور.</param>
/// <param name="BaleWalletId">شناسهٔ کیف پول بله.</param>
public sealed record CreateContractPaymentCommand(
    Guid ContractId,
    int AmountRial,
    string? BaleBotToken,
    string? BaleWalletId) : IRequest<BaseResult<ContractPaymentDto>>;
