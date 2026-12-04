using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.PartyTypes.Commands.UpdatePartyType;

public sealed class UpdatePartyTypeCommandHandler(
    IAppDbContext db) : IRequestHandler<UpdatePartyTypeCommand, BaseResult<PartyTypeDto>>
{
    public async Task<BaseResult<PartyTypeDto>> Handle(UpdatePartyTypeCommand request, CancellationToken cancellationToken)
    {
        var type = await PartyTypeResolver.OfTenant(db, request.TenantId)
            .FirstOrDefaultAsync(t => t.Id == request.PartyTypeId, cancellationToken)
            ?? throw new NotFoundException("نوع طرف قرارداد یافت نشد.");

        type.Rename(request.Name);
        type.SetDescription(request.Description);
        type.SetDisplayOrder(request.DisplayOrder);
        await db.SaveChangesAsync(cancellationToken);
        return BaseResult.Ok(PartyTypeDto.From(type));
    }
}
