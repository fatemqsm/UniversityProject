using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.PartyTypes.Commands.CreatePartyType;

public sealed class CreatePartyTypeCommandHandler(
    IAppDbContext db) : IRequestHandler<CreatePartyTypeCommand, BaseResult<PartyTypeDto>>
{
    public async Task<BaseResult<PartyTypeDto>> Handle(CreatePartyTypeCommand request, CancellationToken cancellationToken)
    {
        if (!await db.Tenants.AsNoTracking().AnyAsync(t => t.Id == request.TenantId, cancellationToken))
            throw new NotFoundException("Tenant یافت نشد.");

        var tenantTypes = PartyTypeResolver.OfTenant(db, request.TenantId).AsNoTracking();
        var displayOrder = request.DisplayOrder
            ?? (await tenantTypes.MaxAsync(t => (int?)t.DisplayOrder, cancellationToken) ?? 0) + 1;
        var type = PartyType.Create(request.TenantId, request.Code, request.Name, displayOrder, request.Description);

        var exists = await tenantTypes.AnyAsync(t => t.Code == type.Code, cancellationToken);
        if (exists)
            throw new DomainException("partytype.code.exists", "این کد نوع طرف قرارداد قبلاً ثبت شده است.");

        db.Add(type);
        await db.SaveChangesAsync(cancellationToken);
        return BaseResult.Ok(PartyTypeDto.From(type));
    }
}
