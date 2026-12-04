using ContractPlatform.Application.Features.Payments.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.Payments.Commands.HandleBaleWebhook;

public sealed record HandleBaleWebhookCommand(BaleUpdateDto Update) : IRequest;
