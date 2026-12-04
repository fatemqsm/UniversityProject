using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Application.Features.ContractRequests.Dtos;

public sealed record WizardFieldDto(
    Guid FieldId,
    Guid StepId,
    string Key,
    string Label,
    string FieldType,
    string Source,
    bool Required,
    bool Editable,
    string? Placeholder,
    string? DefaultValue,
    string? ValidationJson,
    string? OptionsJson,
    string? Value);

public sealed record WizardStepDto(
    Guid StepId,
    string Title,
    int DisplayOrder,
    IReadOnlyList<WizardFieldDto> Fields,
    string Kind = "Fields",
    string? Audience = null);

public sealed record ContractRequestCapabilitiesDto(
    string ViewerRole,
    bool CanSelectTemplate,
    bool CanSaveDraft,
    bool CanSubmit,
    bool CanEditFields,
    bool CanCreateAmendment,
    bool CanApproveAmendment,
    bool CanReject,
    bool CanAddComment,
    bool CanViewWizard = false,
    bool CanCancel = false,
    bool CanSetRequiresPayment = false,
    bool CanSetPaymentResponsibility = false,
    bool CanEditContractBody = false,
    bool CanEditContractDates = false);

public sealed record ContractRequestWizardDto(
    Guid RequestId,
    string Status,
    Guid? TemplateId,
    Guid? TemplateVersionId,
    string? TemplateName,
    Guid RequesterPartyId,
    string RequesterName,
    Guid TargetPartyId,
    string TargetName,
    string ContentHtml,
    string RenderedHtml,
    ContractRequestCapabilitiesDto Capabilities,
    IReadOnlyList<ContractTemplateListItemDto> ApplicableTemplates,
    IReadOnlyList<WizardStepDto> Steps,
    bool RequiresPayment = false,
    bool RequesterManagesContract = false,
    PaymentResponsibility PaymentResponsibility = PaymentResponsibility.Requester,
    IReadOnlyList<WizardFieldDto>? SystemFields = null,
    string? StartDate = null,
    string? EndDate = null)
{
    public string StatusLabel => AuditText.Label(Status);
}

public sealed record RequestCommentDto(
    Guid Id,
    Guid PartyId,
    string PartyName,
    string Body,
    DateTime CreatedAt);

public sealed record RequestAmendmentDto(
    Guid ContractId,
    string ContractNumber,
    string Status,
    int VersionNumber,
    string Body,
    Guid CreatedByPartyId,
    DateTime CreatedAt)
{
    public string StatusLabel => AuditText.Label(Status);
}

public sealed record RequestAttachmentDto(
    Guid Id,
    string FileName,
    string ContentType,
    long SizeBytes,
    Guid UploadedByUserId,
    Guid UploadedByPartyId,
    DateTime CreatedAt);

public sealed record ContractRequestAuditDto(
    Guid Id,
    string Action,
    string EntityType,
    Guid? UserId,
    string? PreviousStatus,
    string? NewStatus,
    DateTime CreatedAt);

public sealed record RequestFieldValueInput(string Key, string? Value);
