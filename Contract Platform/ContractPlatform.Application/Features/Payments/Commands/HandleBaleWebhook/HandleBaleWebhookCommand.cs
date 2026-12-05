using ContractPlatform.Application.Features.Payments.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.Payments.Commands.HandleBaleWebhook;

/// <param name="Update">رویداد دریافتی از وب‌هوک بله.</param>
public sealed record HandleBaleWebhookCommand(BaleUpdateDto Update) : IRequest;
