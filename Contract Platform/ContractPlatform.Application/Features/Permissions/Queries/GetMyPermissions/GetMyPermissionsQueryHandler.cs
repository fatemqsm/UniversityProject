using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Features.Permissions.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Permissions.Queries.GetMyPermissions;

// The signed-in user's current permissions (as loaded for this request) and the menu built from them.
// The dashboard loads this on every app start; it is for UI visibility only.
public sealed class GetMyPermissionsQueryHandler(ICurrentUser currentUser)
    : IRequestHandler<GetMyPermissionsQuery, BaseResult<MyAccessDto>>
{
    public Task<BaseResult<MyAccessDto>> Handle(GetMyPermissionsQuery request, CancellationToken cancellationToken)
    {
        var menu = NavigationMenu.For(currentUser);
        return Task.FromResult(BaseResult.Ok(new MyAccessDto(
            currentUser.Permissions.OrderBy(c => c, StringComparer.Ordinal).ToList(),
            menu,
            NavigationMenu.HomeHref(menu, currentUser))));
    }
}
