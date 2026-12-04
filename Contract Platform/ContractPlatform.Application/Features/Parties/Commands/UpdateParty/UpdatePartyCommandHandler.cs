using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using ContractPlatform.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Parties.Commands.UpdateParty;

public sealed class UpdatePartyCommandHandler(
    IAppDbContext db,
    ICurrentUser currentUser) : IRequestHandler<UpdatePartyCommand, BaseResult<PartyDto>>
{
    public async Task<BaseResult<PartyDto>> Handle(UpdatePartyCommand request, CancellationToken cancellationToken)
    {
        var party = await db.Parties.IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == request.PartyId, cancellationToken)
            ?? throw new NotFoundException("طرف قرارداد یافت نشد.");
        // System.Users.Manage edits from the user screen; System.Parties.Manage from the parties screen.
        // A tenant user with Parties.Update stays in its own tenant.
        if (!currentUser.Has(PermissionCatalog.SystemUsersManage))
            currentUser.EnsureTenantScope(party.TenantId, PermissionCatalog.SystemPartiesManage);

        var partyType = await PartyTypeResolver.GetActiveAsync(
            db, party.TenantId, request.PartyTypeId, cancellationToken);

        party.Rename(request.Name);
        party.SetPhone(request.Phone);
        party.ChangePartyType(partyType.Id);
        await db.SaveChangesAsync(cancellationToken);

        return BaseResult.Ok(await db.Parties.IgnoreQueryFilters().AsNoTracking()
            .Where(p => p.Id == party.Id)
            .Select(p => new PartyDto(
                p.Id,
                p.Name,
                new PartyTypeDto(p.PartyType.Id, p.PartyType.Code, p.PartyType.Name),
                p.NationalId,
                p.Users.OrderBy(u => u.CreatedAt).Select(u => u.Email).FirstOrDefault(),
                p.Phone,
                p.IsActive,
                p.BaleWalletId != null && p.BaleWalletId != ""))
            .FirstAsync(cancellationToken));
    }
}
