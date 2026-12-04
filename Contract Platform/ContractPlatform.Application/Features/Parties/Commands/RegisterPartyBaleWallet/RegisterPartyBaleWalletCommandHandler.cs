using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Parties;
using ContractPlatform.Application.Features.Parties.Dtos;
using ContractPlatform.Domain.Enums;
using MediatR;

namespace ContractPlatform.Application.Features.Parties.Commands.RegisterPartyBaleWallet;

public sealed class RegisterPartyBaleWalletCommandHandler(
    IPartyRepository parties,
    IAppDbContext db,
    ICurrentUser user,
    IAuditLogger audit) : IRequestHandler<RegisterPartyBaleWalletCommand, BaseResult<CurrentPartyDto>>
{
    public async Task<BaseResult<CurrentPartyDto>> Handle(RegisterPartyBaleWalletCommand request, CancellationToken cancellationToken)
    {
        var partyId = user.RequireActingParty();
        var party = await parties.GetByIdAsync(user.TenantId, partyId, cancellationToken)
            ?? throw new NotFoundException("طرف قرارداد جاری یافت نشد.");
        var canReceive = await PartyContractRole.CanReceiveContractsAsync(db, party.PartyTypeId, cancellationToken);
        if (!canReceive)
            throw new ForbiddenException("فقط طرف قرارداد می‌تواند توکن بازو و کیف‌پول بله را ثبت کند.");

        var hadCredentials = party.HasBaleCredentials;
        party.ReplaceBaleCredentials(request.BaleBotToken, request.BaleWalletId);
        await db.SaveChangesAsync(cancellationToken);
        await audit.WriteAsync(
            hadCredentials ? AuditAction.PartyBaleWalletUpdated : AuditAction.PartyBaleWalletRegistered,
            AuditEntityType.Party,
            party.Id,
            cancellationToken: cancellationToken);

        return BaseResult.Ok(CurrentPartyDto.From(party, canReceive));
    }
}
