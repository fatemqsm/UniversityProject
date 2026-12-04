using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using pharmacy_common.events.SmsEvents;

namespace ContractPlatform.Infrastructure.Sms;

public static class MassTransitConfiguration
{
    public static IServiceCollection AddSmsMessaging(this IServiceCollection services, IConfiguration configuration)
    {
        var rabbitHost = configuration.GetConnectionString("RabbitConnectionString")
            ?? throw new InvalidOperationException("Connection string 'RabbitConnectionString' is missing.");
        var username = configuration["RabbitMq:Username"]
            ?? throw new InvalidOperationException("RabbitMq:Username is missing.");
        var password = configuration["RabbitMq:Password"]
            ?? throw new InvalidOperationException("RabbitMq:Password is missing.");

        services.AddMassTransit(x =>
        {
            x.UsingRabbitMq((ctx, cfg) =>
            {
                cfg.Host($"rabbitmq://{rabbitHost}", h =>
                {
                    h.Username(username);
                    h.Password(password);
                });

                cfg.Message<SmsEvent>(e => e.SetEntityName("SmsEvents:OtpMessage"));
                cfg.ConfigureEndpoints(ctx);
            });
        });

        return services;
    }
}
