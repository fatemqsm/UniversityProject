using System.Reflection;
using ContractPlatform.Application.Behaviors;
using ContractPlatform.Application.Common;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ContractPlatform.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();
        // Every request must declare its access; a gap stops the application from starting.
        RequestPermissions.EnsureComplete(assembly);
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            // Outermost first: a request without the permission is refused before validation runs.
            cfg.AddOpenBehavior(typeof(PermissionBehavior<,>));
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddValidatorsFromAssembly(assembly);
        return services;
    }
}
