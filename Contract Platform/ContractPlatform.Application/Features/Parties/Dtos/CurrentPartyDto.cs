using ContractPlatform.Application.Features.PartyTypes.Dtos;
using ContractPlatform.Domain.Entities;

namespace ContractPlatform.Application.Features.Parties.Dtos;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="PartyType">اطلاعات نوع طرف قرارداد.</param>
/// <param name="Phone">شمارهٔ تماس.</param>
/// <param name="IsActive">وضعیت فعال بودن رکورد.</param>
/// <param name="CanReceiveContracts">امکان دریافت قرارداد برای این نوع طرف.</param>
/// <param name="HasBaleCredentials">وضعیت ثبت اطلاعات لازم برای اتصال به بله.</param>
/// <param name="HasBaleBotToken">وضعیت ثبت توکن ربات بله.</param>
/// <param name="BaleBotToken">توکن ربات بله برای صدور فاکتور.</param>
/// <param name="HasBaleWallet">وضعیت ثبت کیف پول بله.</param>
/// <param name="BaleWalletId">شناسهٔ کیف پول بله.</param>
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
