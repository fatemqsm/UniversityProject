using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Features.Permissions.Dtos;
using ContractPlatform.Domain;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Permissions.Queries.GetPermissionCatalog;

// The permission-management UI: the Tenant codes the caller may grant (all of them for
// System.Users.Manage, otherwise those it holds). Display only; every grant is checked again.
public sealed class GetPermissionCatalogQueryHandler(ICurrentUser currentUser)
    : IRequestHandler<GetPermissionCatalogQuery, BaseResult<PermissionCatalogDto>>
{
    public Task<BaseResult<PermissionCatalogDto>> Handle(GetPermissionCatalogQuery request, CancellationToken cancellationToken)
    {
        var root = currentUser.Has(PermissionCatalog.SystemUsersManage);
        var grantable = PermissionCatalog.All
            .Where(p => p.Scope == PermissionScope.Tenant && (root || currentUser.Has(p.Code)))
            .ToList();
        var codes = grantable.Select(p => p.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var presets = PermissionBundles.All
            .Select(b => new PermissionPresetDto(b.Key, b.Name, b.Codes.Where(codes.Contains).ToList()))
            .Where(p => p.Codes.Count > 0)
            .ToList();

        return Task.FromResult(BaseResult.Ok(new PermissionCatalogDto(
            grantable.Select(p => new PermissionCatalogItemDto(p.Code, p.Name, p.Module)).ToList(),
            presets)));
    }
}
