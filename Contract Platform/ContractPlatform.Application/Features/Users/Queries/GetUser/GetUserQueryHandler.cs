using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.Users.Dtos;
using ContractPlatform.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContractPlatform.Application.Features.Users.Queries.GetUser;

public sealed class GetUserQueryHandler(
    IAppDbContext db,
    ICurrentUser currentUser) : IRequestHandler<GetUserQuery, BaseResult<AdminUserDto>>
{
    public async Task<BaseResult<AdminUserDto>> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        // A tenant user admin sees only its own tenant's users.
        var anyTenant = currentUser.Has(PermissionCatalog.SystemUsersView);
        var tenantId = currentUser.TenantId;

        return BaseResult.Ok(await AdminUserMapper.Project(
                db.Users.IgnoreQueryFilters().AsNoTracking()
                    .Where(x => x.Id == request.UserId
                        && x.PartyId != null
                        && (anyTenant || x.Party!.TenantId == tenantId)))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("کاربر یافت نشد."));
    }
}
