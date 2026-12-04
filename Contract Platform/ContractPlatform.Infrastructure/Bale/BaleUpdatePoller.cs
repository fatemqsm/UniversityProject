using System.Collections.Concurrent;
using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Features.Payments.Commands.HandleBaleWebhook;
using ContractPlatform.Domain.Enums;
using ContractPlatform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ContractPlatform.Infrastructure.Bale;

public sealed class BaleUpdatePoller(
    IServiceScopeFactory scopes,
    ILogger<BaleUpdatePoller> logger) : BackgroundService
{
    private readonly ConcurrentDictionary<string, int> _offsets = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, byte> _webhooksCleared = new(StringComparer.Ordinal);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var hadOpenPayments = false;
            try
            {
                hadOpenPayments = await PollOnceAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Bale getUpdates poll failed.");
            }

            try
            {
                await Task.Delay(hadOpenPayments ? TimeSpan.FromSeconds(1) : TimeSpan.FromSeconds(5), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }

    private async Task<bool> PollOnceAsync(CancellationToken cancellationToken)
    {
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ContractPlatformDbContext>();
        var bale = scope.ServiceProvider.GetRequiredService<IBaleBotClient>();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var botTokens = await db.ContractPayments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.Status == ContractPaymentStatus.InvoiceSent || x.Status == ContractPaymentStatus.Paid)
            .Select(x => x.PayeeBotToken != null && x.PayeeBotToken != ""
                ? x.PayeeBotToken
                : x.PayeeParty.BaleBotToken)
            .Where(token => token != null && token != "")
            .Distinct()
            .ToListAsync(cancellationToken);

        var pollable = botTokens.Where(token => bale.IsBotToken(token)).Cast<string>().ToArray();
        if (pollable.Length == 0)
            return botTokens.Count > 0 || await db.ContractPayments.IgnoreQueryFilters().AnyAsync(
                x => x.Status == ContractPaymentStatus.InvoiceSent || x.Status == ContractPaymentStatus.Paid,
                cancellationToken);

        foreach (var botToken in pollable)
        {
            if (_webhooksCleared.TryAdd(botToken, 0))
                await bale.DeleteWebhookAsync(botToken, cancellationToken);

            var offset = _offsets.GetValueOrDefault(botToken);
            var updates = await bale.GetUpdatesAsync(botToken, offset, cancellationToken);
            foreach (var update in updates)
            {
                if (update.UpdateId >= offset)
                    _offsets[botToken] = update.UpdateId + 1;
                await mediator.Send(new HandleBaleWebhookCommand(update), cancellationToken);
            }
        }

        return true;
    }
}
