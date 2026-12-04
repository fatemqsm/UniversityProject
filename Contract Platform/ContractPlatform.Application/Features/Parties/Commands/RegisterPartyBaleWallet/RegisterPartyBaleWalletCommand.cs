using ContractPlatform.Application.Features.Parties.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Parties.Commands.RegisterPartyBaleWallet;

public sealed record RegisterPartyBaleWalletCommand(
    string BaleBotToken,
    string BaleWalletId) : IRequest<BaseResult<CurrentPartyDto>>;
