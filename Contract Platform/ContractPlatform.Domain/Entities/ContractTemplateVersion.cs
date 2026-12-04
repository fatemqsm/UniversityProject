using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.DomainServices;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Domain.Entities;

public sealed class ContractTemplateVersion : Entity
{
    public Guid TemplateId { get; private set; }
    public ContractTemplate Template { get; private set; } = null!;
    public int VersionNumber { get; private set; }
    public TemplateVersionStatus Status { get; private set; }
    public string ContentHtml { get; private set; } = string.Empty;
    public DateTime? PublishedAt { get; private set; }
    public Guid? CreatedByUserId { get; private set; }
    public User? CreatedByUser { get; private set; }

    private readonly List<ContractTemplateStep> _steps = [];
    private readonly List<ContractTemplateField> _fields = [];

    public IReadOnlyCollection<ContractTemplateStep> Steps => _steps.AsReadOnly();
    public IReadOnlyCollection<ContractTemplateField> Fields => _fields.AsReadOnly();

    private ContractTemplateVersion() { }

    internal static ContractTemplateVersion CreateDraft(
        Guid templateId,
        int versionNumber,
        Guid createdByUserId,
        string? contentHtml = null)
    {
        return new ContractTemplateVersion
        {
            Id = Guid.NewGuid(),
            TemplateId = templateId,
            VersionNumber = versionNumber,
            Status = TemplateVersionStatus.Draft,
            ContentHtml = contentHtml ?? string.Empty,
            CreatedByUserId = createdByUserId == Guid.Empty ? null : createdByUserId,
            CreatedAt = DateTime.UtcNow
        };
    }

    internal static ContractTemplateVersion CreatePublished(
        Guid templateId,
        int versionNumber,
        Guid createdByUserId,
        string contentHtml)
    {
        var version = CreateDraft(templateId, versionNumber, createdByUserId, contentHtml);
        version.Status = TemplateVersionStatus.Published;
        version.PublishedAt = DateTime.UtcNow;
        return version;
    }

    internal ContractTemplateVersion CloneAsDraft(Guid templateId, int versionNumber, Guid createdByUserId)
    {
        var clone = CreateDraft(templateId, versionNumber, createdByUserId, ContentHtml);
        var stepMap = new Dictionary<Guid, Guid>();
        foreach (var step in _steps.OrderBy(s => s.DisplayOrder))
        {
            var copied = ContractTemplateStep.Create(clone.Id, step.Title, step.DisplayOrder, step.Audience);
            stepMap[step.Id] = copied.Id;
            clone._steps.Add(copied);
        }

        foreach (var field in _fields.OrderBy(f => f.DisplayOrder))
        {
            if (!stepMap.TryGetValue(field.StepId, out var newStepId))
                continue;
            clone._fields.Add(ContractTemplateField.Create(
                clone.Id,
                newStepId,
                field.Key,
                field.Label,
                field.FieldType,
                field.Source,
                field.Required,
                field.Editable,
                field.DefaultValue,
                field.Placeholder,
                field.DisplayOrder,
                field.ValidationJson,
                field.OptionsJson));
        }

        return clone;
    }

    internal void SetContent(string contentHtml)
    {
        EnsureDraft();
        ContentHtml = contentHtml ?? string.Empty;
        UpdatedAt = DateTime.UtcNow;
    }

    internal void ReplaceStepsAndFields(
        IReadOnlyList<(string Title, int DisplayOrder, WizardStepAudience Audience)> steps,
        IReadOnlyList<TemplateFieldDraft> fields)
    {
        EnsureDraft();
        _fields.Clear();
        _steps.Clear();

        var stepIdsByOrder = new Dictionary<int, Guid>();
        foreach (var step in steps.OrderBy(s => s.DisplayOrder))
        {
            var entity = ContractTemplateStep.Create(Id, step.Title, step.DisplayOrder, step.Audience);
            _steps.Add(entity);
            stepIdsByOrder[step.DisplayOrder] = entity.Id;
        }

        foreach (var field in fields.OrderBy(f => f.DisplayOrder))
        {
            if (!stepIdsByOrder.TryGetValue(field.StepDisplayOrder, out var stepId))
                throw new DomainException("template.field.step.missing", $"مرحله فیلد {field.Key} یافت نشد.");

            _fields.Add(ContractTemplateField.Create(
                Id,
                stepId,
                field.Key,
                field.Label,
                field.FieldType,
                field.Source,
                field.Required,
                field.Editable,
                field.DefaultValue,
                field.Placeholder,
                field.DisplayOrder,
                field.ValidationJson,
                field.OptionsJson));
        }

        UpdatedAt = DateTime.UtcNow;
    }

    internal void Publish()
    {
        EnsureDraft();
        ContractTemplatePublishValidator.EnsureCanPublish(this);
        Status = TemplateVersionStatus.Published;
        PublishedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public string Render(IReadOnlyDictionary<string, string> values)
        => TemplatePlaceholders.Render(ContentHtml, values);

    private void EnsureDraft()
    {
        if (Status != TemplateVersionStatus.Draft)
            throw new DomainException("template.version.immutable", "نسخه منتشرشده قالب قابل ویرایش نیست.");
    }
}

public sealed record TemplateFieldDraft(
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
