using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using MediatR;

namespace ContractPlatform.Application.Behaviors;

// Enforces RequestPermissions for every request, whatever sent it (controller, webhook, poller).
// Handlers still check the record: party membership, ownership and tenant.
public sealed class PermissionBehavior<TRequest, TResponse>(ICurrentUser user)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // Startup guarantees an entry (RequestPermissions.EnsureComplete); fail closed regardless.
        var requirement = RequestPermissions.For(typeof(TRequest))
            ?? throw new ForbiddenException("برای این عملیات دسترسی تعریف نشده است.");
        if (requirement.Access is RequestAccess.Anonymous or RequestAccess.System)
            return next();

        if (!user.IsAuthenticated)
            throw new UnauthorizedAppException("ابتدا وارد سامانه شوید.");
        if (!requirement.IsSatisfiedBy(user.Has))
            throw new ForbiddenException("شما به این عملیات دسترسی ندارید.");

        return next();
    }
}
