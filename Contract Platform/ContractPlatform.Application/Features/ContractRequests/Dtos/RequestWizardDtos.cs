using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractTemplates.Dtos;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Application.Features.ContractRequests.Dtos;

/// <param name="FieldId">شناسهٔ فیلد.</param>
/// <param name="StepId">شناسهٔ مرحله.</param>
/// <param name="Key">کلید مورد برای شناسایی و ارجاع.</param>
/// <param name="Label">عنوان نمایشی فیلد.</param>
/// <param name="FieldType">نوع داده یا کنترل ورودی فیلد.</param>
/// <param name="Source">منبع تأمین مقدار فیلد.</param>
/// <param name="Required">الزامی بودن مقدار فیلد.</param>
/// <param name="Editable">امکان ویرایش فیلد.</param>
/// <param name="Placeholder">متن راهنما در ورودی خالی.</param>
/// <param name="DefaultValue">مقدار پیش‌فرض فیلد.</param>
/// <param name="ValidationJson">قواعد اعتبارسنجی فیلد در قالب JSON.</param>
/// <param name="OptionsJson">گزینه‌های قابل انتخاب فیلد در قالب JSON.</param>
/// <param name="Value">مقدار فیلد.</param>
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

/// <param name="StepId">شناسهٔ مرحله.</param>
/// <param name="Title">عنوان نمایشی.</param>
/// <param name="DisplayOrder">ترتیب نمایش.</param>
/// <param name="Fields">فهرست تعریف فیلدها.</param>
/// <param name="Kind">نوع مورد.</param>
/// <param name="Audience">گروه کاربری مخاطب این مرحله.</param>
public sealed record WizardStepDto(
    Guid StepId,
    string Title,
    int DisplayOrder,
    IReadOnlyList<WizardFieldDto> Fields,
    string Kind = "Fields",
    string? Audience = null);

/// <param name="ViewerRole">نقش کاربر مشاهده‌کننده در درخواست.</param>
/// <param name="CanSelectTemplate">امکان انتخاب قالب برای کاربر.</param>
/// <param name="CanSaveDraft">امکان ذخیرهٔ پیش‌نویس برای کاربر.</param>
/// <param name="CanSubmit">امکان ارسال درخواست برای کاربر.</param>
/// <param name="CanEditFields">امکان ویرایش فیلدها برای کاربر.</param>
/// <param name="CanCreateAmendment">امکان ایجاد اصلاحیه برای کاربر.</param>
/// <param name="CanApproveAmendment">امکان تأیید اصلاحیه برای کاربر.</param>
/// <param name="CanReject">امکان رد درخواست برای کاربر.</param>
/// <param name="CanAddComment">امکان ثبت نظر برای کاربر.</param>
/// <param name="CanViewWizard">امکان مشاهدهٔ فرم مرحله‌ای برای کاربر.</param>
/// <param name="CanCancel">امکان لغو برای کاربر.</param>
/// <param name="CanSetRequiresPayment">امکان تعیین نیاز به پرداخت برای کاربر.</param>
/// <param name="CanSetPaymentResponsibility">امکان تعیین مسئول پرداخت برای کاربر.</param>
/// <param name="CanEditContractBody">امکان ویرایش متن قرارداد برای کاربر.</param>
/// <param name="CanEditContractDates">امکان ویرایش تاریخ‌های قرارداد برای کاربر.</param>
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

/// <param name="RequestId">شناسهٔ درخواست قرارداد.</param>
/// <param name="Status">وضعیت رکورد.</param>
/// <param name="TemplateId">شناسهٔ قالب قرارداد.</param>
/// <param name="TemplateVersionId">شناسهٔ نسخهٔ قالب قرارداد.</param>
/// <param name="TemplateName">نام قالب قرارداد.</param>
/// <param name="RequesterPartyId">شناسهٔ طرف درخواست‌کننده.</param>
/// <param name="RequesterName">نام طرف درخواست‌کننده.</param>
/// <param name="TargetPartyId">شناسهٔ طرف مقابل قرارداد.</param>
/// <param name="TargetName">نام طرف مقابل قرارداد.</param>
/// <param name="ContentHtml">محتوای قرارداد در قالب HTML.</param>
/// <param name="RenderedHtml">متن تولیدشده در قالب HTML.</param>
/// <param name="Capabilities">عملیات مجاز برای کاربر در وضعیت فعلی.</param>
/// <param name="ApplicableTemplates">قالب‌های قابل استفاده برای این درخواست.</param>
/// <param name="Steps">فهرست مراحل فرم.</param>
/// <param name="RequiresPayment">نیاز قرارداد به پرداخت.</param>
/// <param name="RequesterManagesContract">مسئولیت مدیریت قرارداد توسط طرف درخواست‌کننده.</param>
/// <param name="PaymentResponsibility">طرف مسئول پرداخت مبلغ قرارداد.</param>
/// <param name="SystemFields">فهرست فیلدهای قابل تأمین از داده‌های سیستم.</param>
/// <param name="StartDate">تاریخ آغاز قرارداد.</param>
/// <param name="EndDate">تاریخ پایان قرارداد.</param>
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
    /// <summary>عنوان نمایشی وضعیت.</summary>
    public string StatusLabel => AuditText.Label(Status);
}

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="PartyId">شناسهٔ طرف قرارداد.</param>
/// <param name="PartyName">نام طرف قرارداد.</param>
/// <param name="Body">متن محتوا.</param>
/// <param name="CreatedAt">زمان ایجاد رکورد.</param>
public sealed record RequestCommentDto(
    Guid Id,
    Guid PartyId,
    string PartyName,
    string Body,
    DateTime CreatedAt);

/// <param name="ContractId">شناسهٔ قرارداد.</param>
/// <param name="ContractNumber">شمارهٔ قرارداد.</param>
/// <param name="Status">وضعیت رکورد.</param>
/// <param name="VersionNumber">شمارهٔ نسخه.</param>
/// <param name="Body">متن محتوا.</param>
/// <param name="CreatedByPartyId">شناسهٔ طرف ایجادکننده.</param>
/// <param name="CreatedAt">زمان ایجاد رکورد.</param>
public sealed record RequestAmendmentDto(
    Guid ContractId,
    string ContractNumber,
    string Status,
    int VersionNumber,
    string Body,
    Guid CreatedByPartyId,
    DateTime CreatedAt)
{
    /// <summary>عنوان نمایشی وضعیت.</summary>
    public string StatusLabel => AuditText.Label(Status);
}

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="FileName">نام فایل.</param>
/// <param name="ContentType">نوع رسانه‌ای فایل (MIME).</param>
/// <param name="SizeBytes">اندازهٔ فایل به بایت.</param>
/// <param name="UploadedByUserId">شناسهٔ کاربر بارگذار فایل.</param>
/// <param name="UploadedByPartyId">شناسهٔ طرف بارگذار فایل.</param>
/// <param name="CreatedAt">زمان ایجاد رکورد.</param>
public sealed record RequestAttachmentDto(
    Guid Id,
    string FileName,
    string ContentType,
    long SizeBytes,
    Guid UploadedByUserId,
    Guid UploadedByPartyId,
    DateTime CreatedAt);

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="Action">نوع عملیات ثبت‌شده.</param>
/// <param name="EntityType">نوع موجودیت مرتبط با عملیات.</param>
/// <param name="UserId">شناسهٔ کاربر.</param>
/// <param name="PreviousStatus">وضعیت پیش از عملیات.</param>
/// <param name="NewStatus">وضعیت پس از عملیات.</param>
/// <param name="CreatedAt">زمان ایجاد رکورد.</param>
public sealed record ContractRequestAuditDto(
    Guid Id,
    string Action,
    string EntityType,
    Guid? UserId,
    string? PreviousStatus,
    string? NewStatus,
    DateTime CreatedAt);

/// <param name="Key">کلید مورد برای شناسایی و ارجاع.</param>
/// <param name="Value">مقدار فیلد.</param>
public sealed record RequestFieldValueInput(string Key, string? Value);
