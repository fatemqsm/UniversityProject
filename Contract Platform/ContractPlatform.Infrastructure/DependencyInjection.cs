using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Infrastructure.Bale;
using ContractPlatform.Infrastructure.FileStorage;
using ContractPlatform.Infrastructure.Identity;
using ContractPlatform.Infrastructure.Persistence;
using ContractPlatform.Infrastructure.Repositories;
using ContractPlatform.Infrastructure.Services;
using ContractPlatform.Infrastructure.Sms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StackExchange.Redis;

namespace ContractPlatform.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SqlServer")
            ?? throw new InvalidOperationException("Connection string 'SqlServer' is missing.");

        services.AddDbContext<ContractPlatformDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<ContractPlatformDbContext>());
        services.AddScoped<CurrentUser>();
        services.AddScoped<ICurrentUser>(sp => sp.GetRequiredService<CurrentUser>());
        services.AddScoped<ICurrentUserSetter>(sp => sp.GetRequiredService<CurrentUser>());

        services.AddScoped<IContractRequestRepository, ContractRequestRepository>();
        services.AddScoped<IContractRepository, ContractRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPartyRepository, PartyRepository>();
        services.AddScoped<ITemplateRepository, TemplateRepository>();
        services.AddScoped<ITemplateVersionRepository, TemplateVersionRepository>();
        services.AddScoped<IContractPaymentRepository, ContractPaymentRepository>();

        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<IOtpService, Sha256OtpService>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        var fileStorage = new FileStorageOptions();
        var configuredRoot = configuration[$"{FileStorageOptions.SectionName}:RootPath"];
        if (!string.IsNullOrWhiteSpace(configuredRoot))
            fileStorage.RootPath = configuredRoot.Trim();
        services.AddSingleton(fileStorage);
        services.AddScoped<IFileStorage, LocalFileStorage>();
        services.AddScoped<IContractNumberGenerator, ContractNumberGenerator>();
        services.AddScoped<IAuditLogger, AuditLogger>();
        services.AddScoped<IIdempotencyStore, IdempotencyStore>();

        services.AddSingleton(ReadOtpOptions(configuration));
        services.AddSingleton<IConnectionMultiplexer>(_ => CreateRedis(configuration));
        services.AddSmsMessaging(configuration);
        services.AddScoped<IPhoneOtpService, PhoneOtpService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddHttpClient<IBaleBotClient, BaleBotClient>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(25);
        });
        services.AddHostedService<BaleUpdatePoller>();

        return services;
    }

    private static OtpOptions ReadOtpOptions(IConfiguration configuration)
    {
        var options = new OtpOptions();
        if (int.TryParse(configuration[$"{OtpOptions.SectionName}:Length"], out var length))
            options.Length = length;
        if (int.TryParse(configuration[$"{OtpOptions.SectionName}:ExpirationInSeconds"], out var expiration))
            options.ExpirationInSeconds = expiration;
        if (bool.TryParse(configuration[$"{OtpOptions.SectionName}:ReturnDevCode"], out var returnDevCode))
            options.ReturnDevCode = returnDevCode;
        return options;
    }

    private static IConnectionMultiplexer CreateRedis(IConfiguration configuration)
    {
        var redisConnectionString = configuration.GetConnectionString("Redis")
            ?? throw new InvalidOperationException("Connection string 'Redis' is missing.");

        var redisOptions = ConfigurationOptions.Parse(redisConnectionString, true);
        redisOptions.AbortOnConnectFail = false;
        return ConnectionMultiplexer.Connect(redisOptions);
    }
}
