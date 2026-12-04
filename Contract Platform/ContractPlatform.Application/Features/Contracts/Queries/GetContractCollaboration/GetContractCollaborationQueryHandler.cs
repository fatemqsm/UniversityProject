using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using MediatR;

namespace ContractPlatform.Application.Features.Contracts.Queries.GetContractCollaboration;

public sealed class GetContractCollaborationQueryHandler(
    IContractRepository contracts,
    IContractRequestRepository requests,
    ITemplateRepository templates,
    ITemplateVersionRepository versions,
    IPartyRepository parties,
    IAppDbContext db,
    ICurrentUser user) : IRequestHandler<GetContractCollaborationQuery, BaseResult<ContractCollaborationDto>>
{
    public async Task<BaseResult<ContractCollaborationDto>> Handle(
        GetContractCollaborationQuery request,
        CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(user.TenantId, request.ContractId, cancellationToken)
            ?? throw new NotFoundException("قرارداد یافت نشد.");
        ContractAccess.EnsureCanView(user, contract);

        IReadOnlyList<WizardStepDto> wizard = [];
        IReadOnlyList<RequestCommentDto> comments = [];
        IReadOnlyList<RequestAttachmentDto> attachments = [];

        if (contract.ContractRequestId is Guid requestId)
        {
            var entity = await requests.GetByIdAsync(user.TenantId, requestId, cancellationToken);
            if (entity is not null)
            {
                var authors = await RequestCommentMapping.LoadAuthorPartiesAsync(
                    db,
                    entity.Comments.Select(c => c.AuthorUserId),
                    cancellationToken);
                comments = entity.Comments.OrderBy(c => c.CreatedAt)
                    .Select(c => RequestCommentMapping.ToDto(c, authors))
                    .ToList();
                attachments = entity.Attachments.OrderBy(a => a.CreatedAt)
                    .Select(a => new RequestAttachmentDto(
                        a.Id, a.FileName, a.ContentType, a.SizeBytes, a.UploadedByUserId,
                        a.UploadedByUser.PartyId ?? Guid.Empty, a.CreatedAt))
                    .ToList();

                if (entity.TemplateVersionId is Guid versionId && entity.TemplateId is Guid templateId)
                {
                    var version = await versions.GetByIdAsync(user.TenantId, versionId, cancellationToken);
                    var template = await templates.GetByIdAsync(user.TenantId, templateId, cancellationToken);
                    var requester = await parties.GetByIdAsync(user.TenantId, entity.RequesterPartyId, cancellationToken);
                    var target = await parties.GetByIdAsync(user.TenantId, entity.TargetPartyId, cancellationToken);
                    if (version is not null && template is not null && requester is not null && target is not null)
                    {
                        var capabilities = ContractRequestAccess.Capabilities(user, entity, contract.Status.ToString(), version);
                        wizard = RequestWizardMapper.Map(
                            entity, requester, target, capabilities, [], template, version).Steps;
                    }
                }
            }
        }

        return BaseResult.Ok(new ContractCollaborationDto(
            contract.Id,
            contract.ContractRequestId,
            ContractAccess.CanViewBody(user, contract),
            ContractAccess.CanEditBody(user, contract),
            wizard,
            comments,
            attachments));
    }
}
