using System.Security.Cryptography;
using System.Text;
using ContractPlatform.Application.Features.Payments.Commands.HandleBaleWebhook;
using ContractPlatform.Application.Features.Payments.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContractPlatform.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1/webhooks/bale")]
public sealed class BaleWebhookController(
    IMediator mediator,
    IConfiguration configuration,
    IWebHostEnvironment environment) : ControllerBase
{
    // Anonymous, so the shared secret is the only guard: without one configured the endpoint is closed
    // (except in Development), since a forged successful_payment would mark an invoice paid.
    /// <summary>دریافت و پردازش رویداد وب‌هوک بله</summary>
    /// <param name="update">رویداد ارسالی از وب‌هوک بله.</param>
    /// <param name="cancellationToken">توکن لغو عملیات.</param>
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] BaleUpdateDto update, CancellationToken cancellationToken)
    {
        var expected = configuration["Bale:WebhookSecret"];
        if (string.IsNullOrWhiteSpace(expected))
        {
            if (!environment.IsDevelopment())
                return Unauthorized();
        }
        else
        {
            var secret = Request.Headers["X-Telegram-Bot-Api-Secret-Token"].FirstOrDefault()
                ?? Request.Headers["X-Bale-Bot-Api-Secret-Token"].FirstOrDefault();
            if (secret is null || !CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(secret)))
                return Unauthorized();
        }

        await mediator.Send(new HandleBaleWebhookCommand(update ?? new BaleUpdateDto()), cancellationToken);
        return Ok();
    }
}
