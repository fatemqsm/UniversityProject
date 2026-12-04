using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Tenants.Dtos;
using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Tenants.Commands.CreateTenant;

public sealed class CreateTenantCommandHandler(
    IAppDbContext db) : IRequestHandler<CreateTenantCommand, BaseResult<TenantDto>>
{
    public async Task<BaseResult<TenantDto>> Handle(CreateTenantCommand request, CancellationToken cancellationToken)
    {
        var tenant = Tenant.Create(request.Name, request.Code);
        var exists = await db.Tenants.AsNoTracking()
            .AnyAsync(t => t.Code == tenant.Code, cancellationToken);
        if (exists)
            throw new DomainException("tenant.code.exists", "این کد Tenant قبلاً ثبت شده است.");

        db.Add(tenant);
        TenantDefaults.Add(db, tenant.Id);
        await db.SaveChangesAsync(cancellationToken);
        return BaseResult.Ok(new TenantDto(tenant.Id, tenant.Name, tenant.Code, tenant.IsActive));
    }
}
