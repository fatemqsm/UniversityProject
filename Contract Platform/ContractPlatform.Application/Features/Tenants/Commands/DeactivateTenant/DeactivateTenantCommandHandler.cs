using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Tenants.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Tenants.Commands.DeactivateTenant;

public sealed class DeactivateTenantCommandHandler(
    IAppDbContext db,
    IPermissionService permissionService) : IRequestHandler<DeactivateTenantCommand, BaseResult<TenantDto>>
{
    public async Task<BaseResult<TenantDto>> Handle(DeactivateTenantCommand request, CancellationToken cancellationToken)
    {
        var tenant = await db.Tenants.FirstOrDefaultAsync(t => t.Id == request.TenantId, cancellationToken)
            ?? throw new NotFoundException("Tenant یافت نشد.");

        tenant.Deactivate();
        await db.SaveChangesAsync(cancellationToken);
        // Every user's snapshot carries its tenant's active state.
        var userIds = await db.Users.IgnoreQueryFilters()
            .Where(u => u.Party!.TenantId == tenant.Id)
            .Select(u => u.Id)
            .ToListAsync(cancellationToken);
        await permissionService.InvalidateAsync(userIds, cancellationToken);
        return BaseResult.Ok(new TenantDto(tenant.Id, tenant.Name, tenant.Code, tenant.IsActive));
    }
}
