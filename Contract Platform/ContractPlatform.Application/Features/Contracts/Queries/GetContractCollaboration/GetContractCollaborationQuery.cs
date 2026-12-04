using ContractPlatform.Application.Features.ContractRequests.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Contracts.Queries.GetContractCollaboration;

public sealed record GetContractCollaborationQuery(Guid ContractId) : IRequest<BaseResult<ContractCollaborationDto>>;

public sealed record ContractCollaborationDto(
    Guid ContractId,
    Guid? ContractRequestId,
    bool CanViewBody,
    bool CanEditBody,
    IReadOnlyList<WizardStepDto> WizardSummary,
    IReadOnlyList<RequestCommentDto> Comments,
    IReadOnlyList<RequestAttachmentDto> Attachments);
