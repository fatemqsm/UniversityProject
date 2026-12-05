using MediatR;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.DeleteContractRequestAttachment;

/// <param name="RequestId">شناسهٔ درخواست قرارداد.</param>
/// <param name="AttachmentId">شناسهٔ فایل پیوست.</param>
public sealed record DeleteContractRequestAttachmentCommand(Guid RequestId, Guid AttachmentId) : IRequest;
