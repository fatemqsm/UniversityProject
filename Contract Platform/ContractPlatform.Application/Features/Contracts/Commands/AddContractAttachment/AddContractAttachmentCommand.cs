using ContractPlatform.Application.Features.ContractRequests.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Contracts.Commands.AddContractAttachment;

public sealed record AddContractAttachmentCommand(
    Guid ContractId,
    string FileName,
    string ContentType,
    Stream Content,
    long SizeBytes) : IRequest<BaseResult<RequestAttachmentDto>>;
