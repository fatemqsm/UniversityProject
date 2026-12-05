using ContractPlatform.Application.Features.Parties.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Parties.Commands.RegisterPartyBaleWallet;

/// <param name="BaleBotToken">توکن ربات بله برای صدور فاکتور.</param>
/// <param name="BaleWalletId">شناسهٔ کیف پول بله.</param>
public sealed record RegisterPartyBaleWalletCommand(
    string BaleBotToken,
    string BaleWalletId) : IRequest<BaseResult<CurrentPartyDto>>;
