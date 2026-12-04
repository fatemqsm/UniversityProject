using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Domain.Entities;

public sealed class ContractTemplateStep : Entity
{
    public Guid TemplateVersionId { get; private set; }
    public ContractTemplateVersion TemplateVersion { get; private set; } = null!;
    public string Title { get; private set; } = string.Empty;
    public int DisplayOrder { get; private set; }
    public WizardStepAudience Audience { get; private set; }
    public bool IsActive { get; private set; }

    private ContractTemplateStep() { }

    internal static ContractTemplateStep Create(
        Guid templateVersionId,
        string title,
        int displayOrder,
        WizardStepAudience audience = WizardStepAudience.Requester)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("template.step.title.required", "عنوان مرحله الزامی است.");
        if (!Enum.IsDefined(audience) || audience == 0)
            audience = WizardStepAudience.Requester;

        return new ContractTemplateStep
        {
            Id = Guid.NewGuid(),
            TemplateVersionId = templateVersionId,
            Title = title.Trim(),
            DisplayOrder = displayOrder,
            Audience = audience,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    internal void Rename(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("template.step.title.required", "عنوان مرحله الزامی است.");
        Title = title.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    internal void SetOrder(int displayOrder)
    {
        DisplayOrder = displayOrder;
        UpdatedAt = DateTime.UtcNow;
    }
}
