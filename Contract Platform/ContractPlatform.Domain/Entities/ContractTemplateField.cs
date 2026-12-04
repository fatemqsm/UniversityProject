using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.DomainServices;
using ContractPlatform.Domain.Enums;
using KnownFields = ContractPlatform.Domain.KnownTemplateFields;

namespace ContractPlatform.Domain.Entities;

public sealed class ContractTemplateField : Entity
{
    public Guid TemplateVersionId { get; private set; }
    public ContractTemplateVersion TemplateVersion { get; private set; } = null!;
    public Guid StepId { get; private set; }
    public ContractTemplateStep Step { get; private set; } = null!;
    public string Key { get; private set; } = string.Empty;
    public string Label { get; private set; } = string.Empty;
    public TemplateFieldType FieldType { get; private set; }
    public TemplateFieldSource Source { get; private set; }
    public bool Required { get; private set; }
    public bool Editable { get; private set; }
    public string? DefaultValue { get; private set; }
    public string? Placeholder { get; private set; }
    public int DisplayOrder { get; private set; }
    public string? ValidationJson { get; private set; }
    public string? OptionsJson { get; private set; }
    public bool IsActive { get; private set; }

    private ContractTemplateField() { }

    internal static ContractTemplateField Create(
        Guid templateVersionId,
        Guid stepId,
        string key,
        string label,
        TemplateFieldType fieldType,
        TemplateFieldSource source,
        bool required,
        bool editable,
        string? defaultValue,
        string? placeholder,
        int displayOrder,
        string? validationJson,
        string? optionsJson)
    {
        ContractTemplatePublishValidator.EnsureFieldKey(key);
        if (string.IsNullOrWhiteSpace(label))
            throw new DomainException("template.field.label.required", "برچسب فیلد الزامی است.");
        if (!Enum.IsDefined(source) || source is not (TemplateFieldSource.System or TemplateFieldSource.UserInput))
            throw new DomainException("template.field.source.invalid", "منبع فیلد نامعتبر است.");
        if (source == TemplateFieldSource.System)
        {
            if (!KnownFields.TryGet(key, out var knownSystem) || knownSystem.Source != TemplateFieldSource.System)
                throw new DomainException("template.field.system.unknown", "فیلد سیستمی باید از فهرست فیلدهای سیستم انتخاب شود.");
            fieldType = knownSystem.FieldType;
            required = false;
            editable = false;
        }
        else if (KnownFields.TryGet(key, out var known) && known.Source != source)
            throw new DomainException("template.field.source.invalid", "منبع این فیلد سیستمی را نمی‌توان تغییر داد.");
        if (!Enum.IsDefined(fieldType))
            throw new DomainException("template.field.type.invalid", "نوع فیلد نامعتبر است.");

        return new ContractTemplateField
        {
            Id = Guid.NewGuid(),
            TemplateVersionId = templateVersionId,
            StepId = stepId,
            Key = key.Trim(),
            Label = label.Trim(),
            FieldType = fieldType,
            Source = source,
            Required = required,
            Editable = source == TemplateFieldSource.UserInput && editable,
            DefaultValue = string.IsNullOrWhiteSpace(defaultValue) ? null : defaultValue.Trim(),
            Placeholder = string.IsNullOrWhiteSpace(placeholder) ? null : placeholder.Trim(),
            DisplayOrder = displayOrder,
            ValidationJson = string.IsNullOrWhiteSpace(validationJson) ? null : validationJson.Trim(),
            OptionsJson = string.IsNullOrWhiteSpace(optionsJson) ? null : optionsJson.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }
}
