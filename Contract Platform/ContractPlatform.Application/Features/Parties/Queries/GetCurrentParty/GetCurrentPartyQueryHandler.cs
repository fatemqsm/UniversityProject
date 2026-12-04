using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Parties;
using ContractPlatform.Application.Features.Parties.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.Parties.Queries.GetCurrentParty;

public sealed class GetCurrentPartyQueryHandler(
    IPartyRepository parties,
    IAppDbContext db,
    ICurrentUser user) : IRequestHandler<GetCurrentPartyQuery, BaseResult<CurrentPartyDto>>
{
    public async Task<BaseResult<CurrentPartyDto>> Handle(GetCurrentPartyQuery request, CancellationToken cancellationToken)
    {
        var partyId = user.RequireActingParty();
        var party = await parties.GetByIdAsync(user.TenantId, partyId, cancellationToken)
            ?? throw new NotFoundException("طرف قرارداد جاری یافت نشد.");
        var canReceive = await PartyContractRole.CanReceiveContractsAsync(db, party.PartyTypeId, cancellationToken);
        return BaseResult.Ok(CurrentPartyDto.From(party, canReceive));
    }
}
