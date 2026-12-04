using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.PartyTypes.Commands.ActivatePartyType;

public sealed class ActivatePartyTypeCommandHandler(
    IAppDbContext db) : IRequestHandler<ActivatePartyTypeCommand, BaseResult<PartyTypeDto>>
{
    public async Task<BaseResult<PartyTypeDto>> Handle(ActivatePartyTypeCommand request, CancellationToken cancellationToken)
    {
        var type = await PartyTypeResolver.OfTenant(db, request.TenantId)
            .FirstOrDefaultAsync(t => t.Id == request.PartyTypeId, cancellationToken)
            ?? throw new NotFoundException("نوع طرف قرارداد یافت نشد.");

        type.Activate();
        await db.SaveChangesAsync(cancellationToken);
        return BaseResult.Ok(PartyTypeDto.From(type));
    }
}
