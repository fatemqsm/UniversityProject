using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Tenants.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Tenants.Commands.UpdateTenant;

public sealed class UpdateTenantCommandHandler(
    IAppDbContext db) : IRequestHandler<UpdateTenantCommand, BaseResult<TenantDto>>
{
    public async Task<BaseResult<TenantDto>> Handle(UpdateTenantCommand request, CancellationToken cancellationToken)
    {
        var tenant = await db.Tenants.FirstOrDefaultAsync(t => t.Id == request.TenantId, cancellationToken)
            ?? throw new NotFoundException("Tenant یافت نشد.");

        tenant.Rename(request.Name);
        await db.SaveChangesAsync(cancellationToken);
        return BaseResult.Ok(new TenantDto(tenant.Id, tenant.Name, tenant.Code, tenant.IsActive));
    }
}
