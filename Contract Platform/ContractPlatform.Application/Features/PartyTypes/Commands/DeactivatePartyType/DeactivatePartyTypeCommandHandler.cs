using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.PartyTypes.Commands.DeactivatePartyType;

public sealed class DeactivatePartyTypeCommandHandler(
    IAppDbContext db) : IRequestHandler<DeactivatePartyTypeCommand, BaseResult<PartyTypeDto>>
{
    public async Task<BaseResult<PartyTypeDto>> Handle(DeactivatePartyTypeCommand request, CancellationToken cancellationToken)
    {
        var type = await PartyTypeResolver.OfTenant(db, request.TenantId)
            .FirstOrDefaultAsync(t => t.Id == request.PartyTypeId, cancellationToken)
            ?? throw new NotFoundException("نوع طرف قرارداد یافت نشد.");

        type.Deactivate();
        await db.SaveChangesAsync(cancellationToken);
        return BaseResult.Ok(PartyTypeDto.From(type));
    }
}
