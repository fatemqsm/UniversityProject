using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.PartyTypes.Dtos;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Application.Features.ContractTemplates.Dtos;

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="Name">نام رکورد.</param>
/// <param name="Description">توضیح تکمیلی رکورد.</param>
/// <param name="PartyType">اطلاعات نوع طرف قرارداد.</param>
/// <param name="PartyTypes">فهرست انواع طرف قرارداد.</param>
/// <param name="Scope">دامنهٔ دسترسی یا کاربرد.</param>
/// <param name="Status">وضعیت رکورد.</param>
/// <param name="OwnerPartyName">نام طرف مالک.</param>
/// <param name="ContentHtml">محتوای قرارداد در قالب HTML.</param>
public sealed record ContractTemplateListItemDto(
    Guid Id,
    string Name,
    string? Description,
    PartyTypeDto PartyType,
    IReadOnlyList<PartyTypeDto> PartyTypes,
    string Scope,
    string Status,
    string? OwnerPartyName,
    string? ContentHtml = null)
{
    /// <summary>عنوان نمایشی وضعیت.</summary>
    public string StatusLabel => AuditText.Label(Status);
    /// <summary>عنوان نمایشی دامنهٔ کاربرد.</summary>
    public string ScopeLabel => AuditText.Label(Scope);
}

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="Title">عنوان نمایشی.</param>
/// <param name="DisplayOrder">ترتیب نمایش.</param>
/// <param name="Audience">گروه کاربری مخاطب این مرحله.</param>
public sealed record TemplateStepDto(
    Guid Id,
    string Title,
    int DisplayOrder,
    string Audience);

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="StepId">شناسهٔ مرحله.</param>
/// <param name="Key">کلید مورد برای شناسایی و ارجاع.</param>
/// <param name="Label">عنوان نمایشی فیلد.</param>
/// <param name="FieldType">نوع داده یا کنترل ورودی فیلد.</param>
/// <param name="Source">منبع تأمین مقدار فیلد.</param>
/// <param name="Required">الزامی بودن مقدار فیلد.</param>
/// <param name="Editable">امکان ویرایش فیلد.</param>
/// <param name="DefaultValue">مقدار پیش‌فرض فیلد.</param>
/// <param name="Placeholder">متن راهنما در ورودی خالی.</param>
/// <param name="DisplayOrder">ترتیب نمایش.</param>
/// <param name="ValidationJson">قواعد اعتبارسنجی فیلد در قالب JSON.</param>
/// <param name="OptionsJson">گزینه‌های قابل انتخاب فیلد در قالب JSON.</param>
public sealed record TemplateFieldDto(
    Guid Id,
    Guid StepId,
    string Key,
    string Label,
    string FieldType,
    string Source,
    bool Required,
    bool Editable,
    string? DefaultValue,
    string? Placeholder,
    int DisplayOrder,
    string? ValidationJson,
    string? OptionsJson);

/// <param name="Key">کلید مورد برای شناسایی و ارجاع.</param>
/// <param name="Source">منبع تأمین مقدار فیلد.</param>
/// <param name="FieldType">نوع داده یا کنترل ورودی فیلد.</param>
/// <param name="Label">عنوان نمایشی فیلد.</param>
/// <param name="Category">دسته‌بندی فیلد.</param>
public sealed record KnownTemplateFieldDto(
    string Key,
    string Source,
    string FieldType,
    string Label,
    string Category);

/// <param name="ContentHtml">محتوای قرارداد در قالب HTML.</param>
/// <param name="Steps">فهرست مراحل فرم.</param>
/// <param name="Fields">فهرست تعریف فیلدها.</param>
public sealed record TemplateVersionDto(
    string ContentHtml,
    IReadOnlyList<TemplateStepDto> Steps,
    IReadOnlyList<TemplateFieldDto> Fields);

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="Name">نام رکورد.</param>
/// <param name="Description">توضیح تکمیلی رکورد.</param>
/// <param name="PartyType">اطلاعات نوع طرف قرارداد.</param>
/// <param name="PartyTypes">فهرست انواع طرف قرارداد.</param>
/// <param name="Scope">دامنهٔ دسترسی یا کاربرد.</param>
/// <param name="Status">وضعیت رکورد.</param>
/// <param name="OwnerPartyName">نام طرف مالک.</param>
/// <param name="CanEdit">امکان ویرایش برای کاربر.</param>
/// <param name="CanPublish">امکان انتشار برای کاربر.</param>
/// <param name="CanArchive">امکان بایگانی برای کاربر.</param>
/// <param name="CanClone">امکان تکثیر قالب برای کاربر.</param>
/// <param name="CurrentVersion">شمارهٔ نسخهٔ فعلی قرارداد.</param>
public sealed record ContractTemplateDetailDto(
    Guid Id,
    string Name,
    string? Description,
    PartyTypeDto PartyType,
    IReadOnlyList<PartyTypeDto> PartyTypes,
    string Scope,
    string Status,
    string? OwnerPartyName,
    bool CanEdit,
    bool CanPublish,
    bool CanArchive,
    bool CanClone,
    TemplateVersionDto? CurrentVersion)
{
    /// <summary>عنوان نمایشی وضعیت.</summary>
    public string StatusLabel => AuditText.Label(Status);
    /// <summary>عنوان نمایشی دامنهٔ کاربرد.</summary>
    public string ScopeLabel => AuditText.Label(Scope);
}

/// <param name="Id">شناسهٔ رکورد.</param>
/// <param name="VersionNumber">شمارهٔ نسخه.</param>
/// <param name="Status">وضعیت رکورد.</param>
/// <param name="CreatedAt">زمان ایجاد رکورد.</param>
/// <param name="PublishedAt">زمان انتشار نسخه.</param>
public sealed record TemplateVersionListItemDto(
    Guid Id,
    int VersionNumber,
    string Status,
    DateTime CreatedAt,
    DateTime? PublishedAt);

/// <param name="Message">پیام مرتبط با نتیجهٔ عملیات.</param>
public sealed record TemplateValidationIssueDto(string Message);

/// <param name="IsValid">موفقیت اعتبارسنجی.</param>
/// <param name="Errors">فهرست خطاهای مربوط به فیلدها.</param>
public sealed record TemplateValidationResultDto(
    bool IsValid,
    IReadOnlyList<TemplateValidationIssueDto> Errors);

/// <param name="RenderedHtml">متن تولیدشده در قالب HTML.</param>
/// <param name="Validation">نتیجهٔ اعتبارسنجی.</param>
public sealed record TemplatePreviewDto(
    string RenderedHtml,
    TemplateValidationResultDto Validation);

/// <param name="Title">عنوان نمایشی.</param>
/// <param name="DisplayOrder">ترتیب نمایش.</param>
/// <param name="Audience">گروه کاربری مخاطب این مرحله.</param>
public sealed record TemplateStepInput(string Title, int DisplayOrder, WizardStepAudience Audience = WizardStepAudience.Requester);

/// <param name="StepDisplayOrder">ترتیب نمایش مرحله.</param>
/// <param name="Key">کلید مورد برای شناسایی و ارجاع.</param>
/// <param name="Label">عنوان نمایشی فیلد.</param>
/// <param name="FieldType">نوع داده یا کنترل ورودی فیلد.</param>
/// <param name="Source">منبع تأمین مقدار فیلد.</param>
/// <param name="Required">الزامی بودن مقدار فیلد.</param>
/// <param name="Editable">امکان ویرایش فیلد.</param>
/// <param name="DefaultValue">مقدار پیش‌فرض فیلد.</param>
/// <param name="Placeholder">متن راهنما در ورودی خالی.</param>
/// <param name="DisplayOrder">ترتیب نمایش.</param>
/// <param name="ValidationJson">قواعد اعتبارسنجی فیلد در قالب JSON.</param>
/// <param name="OptionsJson">گزینه‌های قابل انتخاب فیلد در قالب JSON.</param>
public sealed record TemplateFieldInput(
    int StepDisplayOrder,
    string Key,
    string Label,
    TemplateFieldType FieldType,
    TemplateFieldSource Source,
    bool Required,
    bool Editable,
    string? DefaultValue,
    string? Placeholder,
    int DisplayOrder,
    string? ValidationJson,
    string? OptionsJson);

public static class TemplateDtoMapper
{
    public static IReadOnlyList<PartyTypeDto> MapPartyTypes(
        ContractTemplate template,
        IEnumerable<PartyType>? resolved = null)
    {
        if (resolved is not null)
        {
            var resolvedDtos = resolved.Select(PartyTypeDto.From).ToList();
            if (resolvedDtos.Count > 0)
                return resolvedDtos;
        }

        var fromJunction = template.ApplicablePartyTypes
            .Select(x => x.PartyType)
            .Where(type => type is not null)
            .Select(PartyTypeDto.From)
            .ToList();
        if (fromJunction.Count > 0)
            return fromJunction;

        return [PartyTypeDto.From(template.PartyType)];
    }

    public static ContractTemplateDetailDto ToDetail(
        ContractTemplate template,
        string? ownerPartyName,
        bool canEdit,
        bool canPublish,
        bool canArchive,
        bool canClone,
        TemplateVersionDto? version,
        IEnumerable<PartyType>? resolvedPartyTypes = null)
    {
        var partyTypes = MapPartyTypes(template, resolvedPartyTypes);
        return new(
            template.Id,
            template.Name,
            template.Description,
            partyTypes[0],
            partyTypes,
            template.Scope.ToString(),
            template.Status.ToString(),
            ownerPartyName,
            canEdit,
            canPublish,
            canArchive,
            canClone,
            version);
    }

    public static ContractTemplateListItemDto ToListItem(
        ContractTemplate template,
        string? contentHtml = null)
    {
        var partyTypes = MapPartyTypes(template);
        return new(
            template.Id,
            template.Name,
            template.Description,
            partyTypes[0],
            partyTypes,
            template.Scope.ToString(),
            template.Status.ToString(),
            template.OwnerParty?.Name,
            contentHtml);
    }

    public static TemplateVersionDto MapVersion(ContractTemplateVersion version)
        => new(
            version.ContentHtml,
            version.Steps.OrderBy(s => s.DisplayOrder).Select(s => new TemplateStepDto(s.Id, s.Title, s.DisplayOrder, s.Audience.ToString())).ToList(),
            version.Fields.OrderBy(f => f.DisplayOrder).Select(f => new TemplateFieldDto(
                f.Id, f.StepId, f.Key, f.Label, f.FieldType.ToString(), f.Source.ToString(),
                f.Required, f.Editable, f.DefaultValue, f.Placeholder, f.DisplayOrder,
                f.ValidationJson, f.OptionsJson)).ToList());
}
