using ContractPlatform.Application.Features.ContractRequests;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.ApproveContractRequestAmendment;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="AmountRial">مبلغ پرداخت به ریال.</param>
/// <param name="BaleBotToken">توکن ربات بله برای صدور فاکتور.</param>
/// <param name="BaleWalletId">شناسهٔ کیف پول بله.</param>
public sealed record ApproveContractRequestAmendmentCommand(
    Guid Id,
    int? AmountRial,
    string? BaleBotToken,
    string? BaleWalletId) : IRequest<BaseResult<ApproveContractRequestResult>>;
