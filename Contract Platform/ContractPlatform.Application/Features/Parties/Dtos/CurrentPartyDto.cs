using ContractPlatform.Application.Features.PartyTypes.Dtos;
using ContractPlatform.Domain.Entities;

namespace ContractPlatform.Application.Features.Parties.Dtos;

public sealed record CurrentPartyDto(
    Guid Id,
    PartyTypeDto PartyType,
    string? Phone,
    bool IsActive,
    bool CanReceiveContracts,
    bool HasBaleCredentials,
    bool HasBaleBotToken,
    string? BaleBotToken,
    bool HasBaleWallet,
    string? BaleWalletId)
{
    public static CurrentPartyDto From(Party party, bool canReceiveContracts)
        => new(
            party.Id,
            PartyTypeDto.From(party.PartyType),
            party.Phone,
            party.IsActive,
            canReceiveContracts,
            party.HasBaleCredentials,
            party.HasBaleBotToken,
            canReceiveContracts ? party.BaleBotToken : null,
            party.HasBaleWallet,
            canReceiveContracts ? party.BaleWalletId : null);
}
