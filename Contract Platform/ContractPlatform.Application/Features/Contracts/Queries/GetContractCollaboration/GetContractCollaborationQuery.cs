using ContractPlatform.Application.Features.ContractRequests.Dtos;
using MediatR;
using ContractPlatform.Application.Common;

namespace ContractPlatform.Application.Features.Contracts.Queries.GetContractCollaboration;

/// <param name="ContractId">شناسهٔ قرارداد.</param>
public sealed record GetContractCollaborationQuery(Guid ContractId) : IRequest<BaseResult<ContractCollaborationDto>>;

/// <param name="ContractId">شناسهٔ قرارداد.</param>
/// <param name="ContractRequestId">شناسهٔ درخواست قرارداد.</param>
/// <param name="CanViewBody">امکان مشاهدهٔ متن قرارداد برای کاربر.</param>
/// <param name="CanEditBody">امکان ویرایش متن برای کاربر.</param>
/// <param name="WizardSummary">خلاصهٔ اطلاعات مراحل درخواست.</param>
/// <param name="Comments">فهرست نظرهای ثبت‌شده.</param>
/// <param name="Attachments">فهرست فایل‌های پیوست.</param>
public sealed record ContractCollaborationDto(
    Guid ContractId,
    Guid? ContractRequestId,
    bool CanViewBody,
    bool CanEditBody,
    IReadOnlyList<WizardStepDto> WizardSummary,
    IReadOnlyList<RequestCommentDto> Comments,
    IReadOnlyList<RequestAttachmentDto> Attachments);
