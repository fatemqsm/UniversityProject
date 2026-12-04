using MediatR;

namespace ContractPlatform.Application.Features.ContractRequests.Commands.DeleteContractRequestAttachment;

public sealed record DeleteContractRequestAttachmentCommand(Guid RequestId, Guid AttachmentId) : IRequest;
