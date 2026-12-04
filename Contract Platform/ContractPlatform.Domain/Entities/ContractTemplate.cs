using ContractPlatform.Domain;
using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.DomainServices;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Domain.Entities;

public sealed class ContractTemplate : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public int PartyTypeId { get; private set; }
    public PartyType PartyType { get; private set; } = null!;

    private readonly List<ContractTemplatePartyType> _applicablePartyTypes = [];
    public IReadOnlyCollection<ContractTemplatePartyType> ApplicablePartyTypes => _applicablePartyTypes.AsReadOnly();

    public TemplateScope Scope { get; private set; }
    public Guid OwnerPartyId { get; private set; }
    public Party OwnerParty { get; private set; } = null!;
    // Null for seeded templates.
    public Guid? CreatedByUserId { get; private set; }
    public User? CreatedByUser { get; private set; }
    public TemplateStatus Status { get; private set; }
    public Guid? CurrentPublishedVersionId { get; private set; }
    public ContractTemplateVersion? CurrentPublishedVersion { get; private set; }
    public Guid? CurrentDraftVersionId { get; private set; }
    public ContractTemplateVersion? CurrentDraftVersion { get; private set; }
    public string Body { get; private set; } = string.Empty;
    public int Version { get; private set; }
    public bool IsActive { get; private set; }

    private readonly List<ContractTemplateVersion> _versions = [];
    public IReadOnlyCollection<ContractTemplateVersion> Versions => _versions.AsReadOnly();

    private ContractTemplate() { }

    public static ContractTemplate Create(
        string name,
        int partyTypeId,
        string body,
        Guid ownerPartyId,
        Guid? createdByUserId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("template.name.required", "نام قالب الزامی است.");
        if (partyTypeId <= 0)
            throw new DomainException("template.partytype.invalid", "نوع طرف قرارداد نامعتبر است.");
        if (string.IsNullOrWhiteSpace(body))
            throw new DomainException("template.body.required", "متن قالب الزامی است.");
        if (ownerPartyId == Guid.Empty)
            throw new DomainException("template.org.owner", "قالب باید به یک طرف قرارداد تعلق داشته باشد.");

        var template = new ContractTemplate
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            PartyTypeId = partyTypeId,
            Scope = TemplateScope.Organization,
            Body = body,
            OwnerPartyId = ownerPartyId,
            CreatedByUserId = createdByUserId,
            Status = TemplateStatus.Published,
            Version = 1,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        template.ReplaceApplicablePartyTypes([partyTypeId]);

        var version = ContractTemplateVersion.CreatePublished(
            template.Id, 1, createdByUserId ?? Guid.Empty, body);
        template._versions.Add(version);
        template.CurrentPublishedVersionId = version.Id;
        return template;
    }

    public static ContractTemplate CreateDraft(
        string name,
        string? description,
        IReadOnlyList<int> partyTypeIds,
        TemplateScope scope,
        Guid ownerPartyId,
        Guid createdByUserId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("template.name.required", "نام قالب الزامی است.");
        if (ownerPartyId == Guid.Empty)
            throw new DomainException("template.org.owner", "قالب باید به یک طرف قرارداد تعلق داشته باشد.");

        var template = new ContractTemplate
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            Scope = scope,
            OwnerPartyId = ownerPartyId,
            CreatedByUserId = createdByUserId == Guid.Empty ? null : createdByUserId,
            Status = TemplateStatus.Draft,
            Body = string.Empty,
            Version = 1,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        template.ReplaceApplicablePartyTypes(partyTypeIds);

        var version = ContractTemplateVersion.CreateDraft(template.Id, 1, createdByUserId);
        template._versions.Add(version);
        template.CurrentDraftVersionId = version.Id;
        return template;
    }

    public void Update(string name, string body, Guid ownerPartyId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("template.name.required", "نام قالب الزامی است.");
        if (string.IsNullOrWhiteSpace(body))
            throw new DomainException("template.body.required", "متن قالب الزامی است.");

        Name = name.Trim();
        Body = body;
        OwnerPartyId = ownerPartyId;
        Version += 1;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateBasicInfo(string name, string? description, IReadOnlyList<int> partyTypeIds)
    {
        EnsureNotArchived();
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("template.name.required", "نام قالب الزامی است.");

        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        ReplaceApplicablePartyTypes(partyTypeIds);
        UpdatedAt = DateTime.UtcNow;
    }

    public ContractTemplateVersion EnsureEditableDraft(Guid userId)
    {
        EnsureNotArchived();
        var draft = CurrentDraft();
        if (draft is not null)
            return draft;

        var published = CurrentPublished()
            ?? throw new DomainException("template.version.missing", "نسخه قابل ویرایش برای قالب یافت نشد.");
        var nextNumber = _versions.Count == 0 ? 1 : _versions.Max(v => v.VersionNumber) + 1;
        var next = published.CloneAsDraft(Id, nextNumber, userId);
        _versions.Add(next);
        CurrentDraftVersionId = next.Id;
        Status = TemplateStatus.Draft;
        UpdatedAt = DateTime.UtcNow;
        return next;
    }

    public void SaveDraftDefinition(
        string name,
        string? description,
        IReadOnlyList<int> partyTypeIds,
        string contentHtml,
        IReadOnlyList<(string Title, int DisplayOrder, WizardStepAudience Audience)> steps,
        IReadOnlyList<TemplateFieldDraft> fields,
        Guid userId)
    {
        UpdateBasicInfo(name, description, partyTypeIds);
        var draft = EnsureEditableDraft(userId);
        draft.SetContent(contentHtml);
        draft.ReplaceStepsAndFields(steps, fields);
        Body = contentHtml ?? string.Empty;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Publish(Guid userId)
    {
        EnsureNotArchived();
        var draft = CurrentDraft() ?? EnsureEditableDraft(userId);
        if (string.IsNullOrWhiteSpace(Name))
            throw new DomainException("template.name.required", "نام قالب الزامی است.");
        if (_applicablePartyTypes.Count == 0 && PartyTypeId <= 0)
            throw new DomainException("template.partytype.invalid", "نوع طرف قرارداد نامعتبر است.");

        draft.Publish();
        CurrentPublishedVersionId = draft.Id;
        CurrentDraftVersionId = null;
        Status = TemplateStatus.Published;
        Version = draft.VersionNumber;
        Body = draft.ContentHtml;
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Archive()
    {
        if (Status == TemplateStatus.Archived)
            return;
        Status = TemplateStatus.Archived;
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        if (Status != TemplateStatus.Archived)
            return;

        Status = CurrentPublished() is not null ? TemplateStatus.Published : TemplateStatus.Draft;
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public ContractTemplate CloneToOrganization(Guid ownerPartyId, Guid createdByUserId)
    {
        var source = CurrentPublished()
            ?? throw new DomainException("template.clone.source", "فقط قالب منتشرشده قابل نسخه‌برداری است.");

        var partyTypeIds = _applicablePartyTypes.Select(x => x.PartyTypeId).ToList();
        if (partyTypeIds.Count == 0)
            partyTypeIds.Add(PartyTypeId);

        var clone = CreateDraft(
            Name,
            Description,
            partyTypeIds,
            TemplateScope.Organization,
            ownerPartyId,
            createdByUserId);

        clone._versions.Clear();
        var draft = source.CloneAsDraft(clone.Id, 1, createdByUserId);
        clone._versions.Add(draft);
        clone.CurrentDraftVersionId = draft.Id;
        clone.Body = draft.ContentHtml;
        return clone;
    }

    public string Render(IReadOnlyDictionary<string, string> values)
        => TemplatePlaceholders.Render(CurrentPublished()?.ContentHtml ?? Body, values);

    public ContractTemplateVersion? CurrentDraft()
        => CurrentDraftVersionId is Guid id
            ? _versions.SingleOrDefault(v => v.Id == id)
            : _versions.SingleOrDefault(v => v.Status == TemplateVersionStatus.Draft);

    public ContractTemplateVersion? CurrentPublished()
        => CurrentPublishedVersionId is Guid id
            ? _versions.SingleOrDefault(v => v.Id == id)
            : _versions
                .Where(v => v.Status == TemplateVersionStatus.Published)
                .OrderByDescending(v => v.VersionNumber)
                .FirstOrDefault();

    public bool CanBeUsedForNewRequests()
        => Status == TemplateStatus.Published && IsActive && CurrentPublished() is not null;

    public void EnsureApplicableTo(
        int requesterPartyTypeId,
        Guid targetPartyId,
        bool requesterManagesContract = false,
        Guid? requesterPartyId = null)
    {
        if (!CanBeUsedForNewRequests())
            throw new DomainException("template.not.usable", "فقط قالب منتشرشده و فعال قابل استفاده است.");

        var ownedByTarget = Scope == TemplateScope.Organization && OwnerPartyId == targetPartyId;
        var ownedByRequester = requesterManagesContract
            && requesterPartyId is Guid editorId
            && Scope == TemplateScope.Organization
            && OwnerPartyId == editorId;
        if (Scope != TemplateScope.Global && !ownedByTarget && !ownedByRequester)
            throw new DomainException("template.scope.mismatch", "این قالب برای طرف قرارداد قابل استفاده نیست.");

        if (!requesterManagesContract && !AppliesTo(requesterPartyTypeId))
            throw new DomainException("template.partytype.mismatch", "این قالب برای نوع متقاضی قرارداد قابل استفاده نیست.");
    }

    public bool AppliesTo(int partyTypeId)
        => _applicablePartyTypes.Count == 0
            ? PartyTypeId == partyTypeId
            : _applicablePartyTypes.Any(x => x.PartyTypeId == partyTypeId);

    private void ReplaceApplicablePartyTypes(IReadOnlyList<int> partyTypeIds)
    {
        var ids = partyTypeIds.Where(id => id > 0).Distinct().ToList();
        if (ids.Count == 0)
            throw new DomainException("template.partytype.invalid", "نوع طرف قرارداد نامعتبر است.");

        _applicablePartyTypes.Clear();
        foreach (var id in ids)
            _applicablePartyTypes.Add(ContractTemplatePartyType.Create(Id, id));
        PartyTypeId = ids[0];
    }

    private void EnsureNotArchived()
    {
        if (Status == TemplateStatus.Archived)
            throw new DomainException("template.archived", "قالب بایگانی‌شده قابل ویرایش نیست.");
    }
}
