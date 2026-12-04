using ContractPlatform.Domain;
using ContractPlatform.Domain.Common;
using ContractPlatform.Domain.DomainEvents;
using ContractPlatform.Domain.DomainServices;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Domain.Entities;

public sealed class ContractRequest : AggregateRoot
{
    public Guid RequesterPartyId { get; private set; }
    public Party RequesterParty { get; private set; } = null!;
    public Guid TargetPartyId { get; private set; }
    public Party TargetParty { get; private set; } = null!;
    public int PartyTypeContractRuleId { get; private set; }
    public PartyTypeContractRule PartyTypeContractRule { get; private set; } = null!;
    // Not mapped; requires PartyTypeContractRule to be loaded. In LINQ use PartyTypeContractRule.ContractType.
    public string ContractType => PartyTypeContractRule.ContractType;
    public ContractRequestStatus Status { get; private set; }
    //public string? Notes { get; private set; }
    public string? MetadataJson { get; private set; }
    public string? RejectionReason { get; private set; }
    public Guid? ResultingContractId { get; private set; }
    public Contract? ResultingContract { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public User CreatedByUser { get; private set; } = null!;
    public Guid? TemplateId { get; private set; }
    public ContractTemplate? Template { get; private set; }
    public Guid? TemplateVersionId { get; private set; }
    public ContractTemplateVersion? TemplateVersion { get; private set; }
    //todo: it is recognizable from db
    public bool RequesterInputCompleted { get; private set; }
    public bool RequiresPayment { get; private set; }
    public bool RequesterManagesContract { get; private set; }
    public PaymentResponsibility PaymentResponsibility { get; private set; } = PaymentResponsibility.Requester;
    public string? StartDate { get; private set; }
    public string? EndDate { get; private set; }

    public Guid ContentEditorPartyId => RequesterManagesContract ? RequesterPartyId : TargetPartyId;
    public Guid PaymentPayerPartyId => PaymentResponsibilityRules.PayerPartyId(RequesterPartyId, TargetPartyId, PaymentResponsibility);
    public Guid PaymentPayeePartyId => PaymentResponsibilityRules.PayeePartyId(RequesterPartyId, TargetPartyId, PaymentResponsibility);

    private readonly List<ContractRequestFieldValue> _fieldValues = [];
    private readonly List<ContractRequestComment> _comments = [];
    private readonly List<ContractRequestAttachment> _attachments = [];

    public IReadOnlyCollection<ContractRequestFieldValue> FieldValues => _fieldValues.AsReadOnly();
    public IReadOnlyCollection<ContractRequestComment> Comments => _comments.AsReadOnly();
    public IReadOnlyCollection<ContractRequestAttachment> Attachments => _attachments.AsReadOnly();

    private ContractRequest() { }

    public static ContractRequest Submit(
        Guid requesterPartyId,
        Guid targetPartyId,
        PartyTypeContractRule contractRule,
        Guid createdByUserId,
        //string? notes = null,
        string? metadataJson = null,
        bool requesterManagesContract = false)
    {
        if (requesterPartyId == targetPartyId)
            throw new DomainException("request.same.party", "متقاضی قرارداد و طرف قرارداد نمی‌توانند یکسان باشند.");

        var request = new ContractRequest
        {
            Id = Guid.NewGuid(),
            RequesterPartyId = requesterPartyId,
            TargetPartyId = targetPartyId,
            PartyTypeContractRuleId = contractRule.Id,
            PartyTypeContractRule = contractRule,
            Status = ContractRequestStatus.Submitted,
            //Notes = notes,
            MetadataJson = metadataJson,
            CreatedByUserId = createdByUserId,
            RequesterManagesContract = requesterManagesContract,
            CreatedAt = DateTime.UtcNow
        };

        request.Raise(new ContractRequestCreated(request.Id, requesterPartyId, targetPartyId));
        return request;
    }

    public static ContractRequest CreateDraftFromTemplate(
        Guid requesterPartyId,
        Guid targetPartyId,
        PartyTypeContractRule contractRule,
        Guid createdByUserId,
        Guid templateId,
        Guid templateVersionId
        //,string? notes = null
        ,
        bool requesterManagesContract = false)
    {
        if (requesterPartyId == targetPartyId)
            throw new DomainException("request.same.party", "متقاضی قرارداد و طرف قرارداد نمی‌توانند یکسان باشند.");

        var request = new ContractRequest
        {
            Id = Guid.NewGuid(),
            RequesterPartyId = requesterPartyId,
            TargetPartyId = targetPartyId,
            PartyTypeContractRuleId = contractRule.Id,
            PartyTypeContractRule = contractRule,
            Status = ContractRequestStatus.Draft,
            //Notes = notes,
            CreatedByUserId = createdByUserId,
            TemplateId = templateId,
            TemplateVersionId = templateVersionId,
            RequesterManagesContract = requesterManagesContract,
            CreatedAt = DateTime.UtcNow
        };

        request.Raise(new ContractRequestCreated(request.Id, requesterPartyId, targetPartyId));
        return request;
    }

    public void SeedFieldValue(ContractTemplateField field, string? value)
    {
        if (_fieldValues.Any(v => v.FieldKey == field.Key))
            return;
        _fieldValues.Add(ContractRequestFieldValue.Create(Id, field.Id, field.Key, value));
    }

    public void ApplyUserInputValues(
        ContractTemplateVersion version,
        IReadOnlyDictionary<string, string?> values,
        bool enforceRequired,
        WizardStepAudience audience = WizardStepAudience.Requester)
    {
        EnsureBoundTemplate();
        if (audience == WizardStepAudience.Requester)
        {
            if (RequesterInputCompleted)
                throw new DomainException("request.requester.wizard.locked", "ویزارد متقاضی قرارداد قبلاً تکمیل شده است.");
            if (Status is not (ContractRequestStatus.Draft or ContractRequestStatus.Submitted or ContractRequestStatus.UnderReview or ContractRequestStatus.AwaitingRequesterInfo))
                throw new DomainException("request.not.editable", "این درخواست در وضعیت قابل ویرایش نیست.");
        }
        else
        {
            if (!RecipientUserInputStillOpen(version))
                throw new DomainException("request.recipient.wizard.locked", "ویزارد طرف قرارداد قبلاً تکمیل شده است.");

            if (Status is not (ContractRequestStatus.Submitted or ContractRequestStatus.UnderReview or ContractRequestStatus.AwaitingRequesterInfo))
                throw new DomainException("request.not.editable", "این درخواست در وضعیت قابل ویرایش نیست.");
        }

        foreach (var field in version.Fields.Where(f => f.IsActive))
        {
            if (!FieldMatchesAudience(version, field, audience))
                continue;

            values.TryGetValue(field.Key, out var incoming);
            if (field.Source != TemplateFieldSource.UserInput || !field.Editable)
                continue;

            var normalized = ContractRequestFieldValidator.NormalizeAndValidate(field, incoming, enforceRequired);
            var existing = _fieldValues.SingleOrDefault(v => v.FieldId == field.Id || v.FieldKey == field.Key);
            if (existing is null)
                _fieldValues.Add(ContractRequestFieldValue.Create(Id, field.Id, field.Key, normalized));
            else
                existing.SetValue(normalized);
        }

        if (audience == WizardStepAudience.Requester && HasFilledRequiredFields(version, WizardStepAudience.Requester))
            RequesterInputCompleted = true;

        if (audience == WizardStepAudience.Recipient)
            RequestRequesterInfoIfNeeded(version);
        else if (audience == WizardStepAudience.Requester)
            ResumeReviewIfRequesterHasInput(version);

        UpdatedAt = DateTime.UtcNow;
    }

    //public void SetNotes(string? notes)
    //{
    //    if (Status is not (ContractRequestStatus.Draft))
    //        throw new DomainException("request.not.editable", "این درخواست در وضعیت قابل ویرایش نیست.");
    //    Notes = string.IsNullOrWhiteSpace(notes) ? Notes : notes.Trim();
    //    UpdatedAt = DateTime.UtcNow;
    //}

    public void SubmitDraft(ContractTemplateVersion version)
    {
        ContractRequestStatusMachine.EnsureCanTransition(Status, ContractRequestStatus.Submitted);
        var values = _fieldValues.ToDictionary(v => v.FieldKey, v => v.Value, StringComparer.OrdinalIgnoreCase);
        foreach (var field in version.Fields.Where(f => f.IsActive && f.Source == TemplateFieldSource.UserInput && f.Required))
        {
            if (!FieldMatchesAudience(version, field, WizardStepAudience.Requester))
                continue;
            values.TryGetValue(field.Key, out var value);
            ContractRequestFieldValidator.NormalizeAndValidate(field, value, enforceRequired: true);
        }

        Status = ContractRequestStatus.Submitted;
        RequesterInputCompleted = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ResubmitAfterMoreInfo(ContractTemplateVersion? version)
    {
        ContractRequestStatusMachine.EnsureCanTransition(Status, ContractRequestStatus.UnderReview);
        if (version is not null)
        {
            var values = _fieldValues.ToDictionary(v => v.FieldKey, v => v.Value, StringComparer.OrdinalIgnoreCase);
            foreach (var field in version.Fields.Where(f => f.IsActive && f.Source == TemplateFieldSource.UserInput && f.Required))
            {
                values.TryGetValue(field.Key, out var value);
                ContractRequestFieldValidator.NormalizeAndValidate(field, value, enforceRequired: true);
            }
        }

        Status = ContractRequestStatus.UnderReview;
        UpdatedAt = DateTime.UtcNow;
        Raise(new ContractRequestReviewed(Id));
    }

    public ContractRequestComment AddComment(Guid userId, string body)
    {
        var comment = ContractRequestComment.Create(Id, userId, body);
        _comments.Add(comment);
        UpdatedAt = DateTime.UtcNow;
        return comment;
    }

    public ContractRequestAttachment AddAttachment(
        Guid userId,
        string fileName,
        string contentType,
        string storagePath,
        long sizeBytes)
    {
        var attachment = ContractRequestAttachment.Create(
            Id, userId, fileName, contentType, storagePath, sizeBytes);
        _attachments.Add(attachment);
        UpdatedAt = DateTime.UtcNow;
        return attachment;
    }

    public ContractRequestAttachment RemoveAttachment(Guid attachmentId, Guid partyId)
    {
        if (Status is ContractRequestStatus.Approved or ContractRequestStatus.Rejected or ContractRequestStatus.Cancelled)
            throw new DomainException("request.attachment.locked", "پس از تأیید، رد یا انصراف امکان حذف پیوست وجود ندارد.");

        var attachment = _attachments.SingleOrDefault(a => a.Id == attachmentId)
            ?? throw new DomainException("request.attachment.missing", "پیوست یافت نشد.");
        // UploadedByUser is loaded with the request (ContractRequestRepository).
        if (attachment.UploadedByUser.PartyId != partyId)
            throw new DomainException("request.attachment.forbidden", "فقط طرف بارگذارنده می‌تواند این پیوست را حذف کند.");

        _attachments.Remove(attachment);
        UpdatedAt = DateTime.UtcNow;
        return attachment;
    }

    public void EnsureCanCreateAmendment()
    {
        if (Status is not (ContractRequestStatus.Submitted or ContractRequestStatus.UnderReview ))
            throw new DomainException("request.amendment.invalid.status", "در این وضعیت امکان ایجاد اصلاحیه نیست.");
    }

    public void StartReview()
    {
        ContractRequestStatusMachine.EnsureCanTransition(Status, ContractRequestStatus.UnderReview);
        Status = ContractRequestStatus.UnderReview;
        UpdatedAt = DateTime.UtcNow;
        Raise(new ContractRequestReviewed(Id));
    }

    public void Approve()
    {
        if (Status is not (ContractRequestStatus.Submitted or ContractRequestStatus.UnderReview ))
            throw new DomainException("request.invalid.status", "این درخواست در وضعیت قابل تأیید نیست.");

        Status = ContractRequestStatus.Approved;
        UpdatedAt = DateTime.UtcNow;
        Raise(new ContractRequestApproved(Id));
    }

    public void Reject(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("request.reject.reason", "دلیل رد الزامی است.");
        if (Status is not (ContractRequestStatus.Submitted or ContractRequestStatus.UnderReview or ContractRequestStatus.AwaitingRequesterInfo))
            throw new DomainException("request.invalid.status", "این درخواست در وضعیت قابل رد نیست.");

        Status = ContractRequestStatus.Rejected;
        RejectionReason = reason.Trim();
        UpdatedAt = DateTime.UtcNow;
        Raise(new ContractRequestRejected(Id, reason));
    }

    public void Cancel(string? reason = null)
    {
        ContractRequestStatusMachine.EnsureCanTransition(Status, ContractRequestStatus.Cancelled);
        Status = ContractRequestStatus.Cancelled;
        if (!string.IsNullOrWhiteSpace(reason))
            RejectionReason = reason.Trim();
        UpdatedAt = DateTime.UtcNow;
        Raise(new ContractRequestCancelled(Id, RejectionReason));
    }

    //public void RequestMoreInfo(string message)
    //{
    //    if (string.IsNullOrWhiteSpace(message))
    //        throw new DomainException("request.moreinfo.message", "پیام درخواست اطلاعات الزامی است.");

    //    Status = ContractRequestStatus.MoreInfoRequested;
    //    Notes = message.Trim();
    //    UpdatedAt = DateTime.UtcNow;
    //}

    public void AttachContract(Guid contractId)
    {
        ResultingContractId = contractId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SelectPublishedTemplate(
        ContractTemplate template,
        ContractTemplateVersion publishedVersion,
        int requesterPartyTypeId,
        Guid targetPartyId,
        bool requiresPayment,
        PaymentResponsibility? paymentResponsibility = null)
    {
        EnsureCanSelectTemplate();
        template.EnsureApplicableTo(
            requesterPartyTypeId,
            targetPartyId,
            RequesterManagesContract,
            RequesterPartyId);
        if (publishedVersion.TemplateId != template.Id || publishedVersion.Id != template.CurrentPublishedVersionId)
            throw new DomainException("request.template.version.invalid", "نسخه منتشرشده قالب نامعتبر است.");

        TemplateId = template.Id;
        TemplateVersionId = publishedVersion.Id;
        ApplyPaymentSettings(requiresPayment, paymentResponsibility);
        if (!HasRequesterUserInputFields(publishedVersion))
            RequesterInputCompleted = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetRequiresPayment(bool requiresPayment, PaymentResponsibility? paymentResponsibility = null)
    {
        EnsureCanChangeRequiresPayment();
        if (TemplateId is null || TemplateVersionId is null)
            throw new DomainException("request.template.missing", "ابتدا باید قالب درخواست انتخاب شود.");

        ApplyPaymentSettings(requiresPayment, paymentResponsibility);
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetContractDates(string? startDate, string? endDate)
    {
        if (Status is ContractRequestStatus.Approved or ContractRequestStatus.Rejected or ContractRequestStatus.Cancelled)
            throw new DomainException("request.dates.locked", "پس از تأیید، رد یا انصراف امکان تغییر تاریخ قرارداد وجود ندارد.");
        if (TemplateId is null || TemplateVersionId is null)
            throw new DomainException("request.template.missing", "ابتدا باید قالب درخواست انتخاب شود.");

        var start = ContractDateRules.Parse(startDate);
        var end = ContractDateRules.Parse(endDate);
        if (start is not null && end is not null)
            ContractDateRules.EnsureRange(start, end);

        StartDate = start;
        EndDate = end;
        UpdatedAt = DateTime.UtcNow;
    }

    public void EnsureContractDatesPresent()
    {
        if (string.IsNullOrWhiteSpace(StartDate) || string.IsNullOrWhiteSpace(EndDate))
            throw new DomainException("request.dates.required", "تاریخ شروع و پایان قرارداد الزامی است.");
        ContractDateRules.EnsureRange(StartDate, EndDate);
    }

    public void EnsureCanChangeRequiresPayment()
    {
        if (Status is ContractRequestStatus.Approved or ContractRequestStatus.Rejected or ContractRequestStatus.Cancelled)
            throw new DomainException("request.payment.locked", "پس از تأیید، رد یا انصراف امکان تغییر وضعیت پرداخت وجود ندارد.");
        if (Status is not (ContractRequestStatus.Submitted or ContractRequestStatus.UnderReview or ContractRequestStatus.AwaitingRequesterInfo))
            throw new DomainException("request.payment.not.editable", "در این وضعیت امکان تغییر وضعیت پرداخت وجود ندارد.");
    }

    private void ApplyPaymentSettings(bool requiresPayment, PaymentResponsibility? paymentResponsibility)
    {
        PaymentResponsibility = PaymentResponsibilityRules.Normalize(
            requiresPayment,
            RequesterManagesContract,
            paymentResponsibility,
            PaymentResponsibility);
        RequiresPayment = requiresPayment;
    }

    public void EnsureCanSelectTemplate()
    {
        if (Status is not (ContractRequestStatus.Submitted or ContractRequestStatus.UnderReview))
            throw new DomainException("request.template.bind.status", "در این وضعیت امکان انتخاب قالب وجود ندارد.");
        if (TemplateId is not null || TemplateVersionId is not null)
            throw new DomainException("request.template.already.bound", "قالب این درخواست قبلاً انتخاب شده است.");
    }

    public void EnsureRequiredFieldsForAudience(ContractTemplateVersion version, WizardStepAudience audience)
    {
        var values = _fieldValues.ToDictionary(v => v.FieldKey, v => v.Value, StringComparer.OrdinalIgnoreCase);
        foreach (var field in version.Fields.Where(f => f.IsActive && f.Source == TemplateFieldSource.UserInput && f.Required))
        {
            if (!FieldMatchesAudience(version, field, audience))
                continue;
            values.TryGetValue(field.Key, out var value);
            ContractRequestFieldValidator.NormalizeAndValidate(field, value, enforceRequired: true);
        }
    }

    public bool BothPartiesHaveCompletedInput(ContractTemplateVersion version)
        => HasCompletedAudienceInput(version, WizardStepAudience.Requester)
           && HasCompletedAudienceInput(version, WizardStepAudience.Recipient);

    public void EnsureBothPartiesHaveCompletedInput(ContractTemplateVersion version)
    {
        if (!BothPartiesHaveCompletedInput(version))
            throw new DomainException(
                "request.parties.input.incomplete",
                "ابتدا باید اطلاعات متقاضی قرارداد و طرف قرارداد تکمیل شود.");
    }

    public bool HasCompletedAudienceInput(ContractTemplateVersion version, WizardStepAudience audience)
    {
        if (audience == WizardStepAudience.Requester && RequesterInputCompleted)
            return true;
        if (!HasUserInputFields(version, audience))
            return true;
        return HasFilledRequiredFields(version, audience);
    }

    public bool HasRequiredUserInputFields(ContractTemplateVersion version, WizardStepAudience audience)
        => version.Fields.Any(f =>
            f.IsActive
            && f.Source == TemplateFieldSource.UserInput
            && f.Required
            && FieldMatchesAudience(version, f, audience));

    public bool RecipientUserInputStillOpen(ContractTemplateVersion version)
    {
        if (!HasUserInputFields(version, WizardStepAudience.Recipient))
            return false;
        if (HasRequiredUserInputFields(version, WizardStepAudience.Recipient))
            return !HasFilledRequiredFields(version, WizardStepAudience.Recipient);
        return !HasAnyFilledUserInput(version, WizardStepAudience.Recipient);
    }

    public IReadOnlyDictionary<string, string> FieldValueMap()
        => _fieldValues
            .Where(v => v.Value is not null)
            .ToDictionary(v => v.FieldKey, v => v.Value!, StringComparer.OrdinalIgnoreCase);

    private void RequestRequesterInfoIfNeeded(ContractTemplateVersion version)
    {
        if (Status is not (ContractRequestStatus.Submitted or ContractRequestStatus.UnderReview))
            return;
        if (RequesterInputCompleted || !NeedsRequesterUserInput(version) || HasAnyFilledRequesterUserInput(version))
            return;

        ContractRequestStatusMachine.EnsureCanTransition(Status, ContractRequestStatus.AwaitingRequesterInfo);
        Status = ContractRequestStatus.AwaitingRequesterInfo;
    }

    private void ResumeReviewIfRequesterHasInput(ContractTemplateVersion version)
    {
        if (Status != ContractRequestStatus.AwaitingRequesterInfo)
            return;
        if (!HasAnyFilledRequesterUserInput(version))
            return;

        ContractRequestStatusMachine.EnsureCanTransition(Status, ContractRequestStatus.UnderReview);
        Status = ContractRequestStatus.UnderReview;
        Raise(new ContractRequestReviewed(Id));
    }

    private bool NeedsRequesterUserInput(ContractTemplateVersion version)
        => version.Fields.Any(f =>
            f.IsActive
            && f.Editable
            && f.Source == TemplateFieldSource.UserInput
            && FieldMatchesAudience(version, f, WizardStepAudience.Requester));

    private bool HasAnyFilledRequesterUserInput(ContractTemplateVersion version)
        => HasAnyFilledUserInput(version, WizardStepAudience.Requester, editableOnly: true);

    private bool HasAnyFilledUserInput(
        ContractTemplateVersion version,
        WizardStepAudience audience,
        bool editableOnly = false)
    {
        var values = _fieldValues.ToDictionary(v => v.FieldKey, v => v.Value, StringComparer.OrdinalIgnoreCase);
        foreach (var field in version.Fields.Where(f =>
                     f.IsActive && f.Source == TemplateFieldSource.UserInput && (!editableOnly || f.Editable)))
        {
            if (!FieldMatchesAudience(version, field, audience))
                continue;
            values.TryGetValue(field.Key, out var value);
            if (!string.IsNullOrWhiteSpace(value))
                return true;
        }

        return false;
    }

    private bool HasRequesterUserInputFields(ContractTemplateVersion version)
        => HasUserInputFields(version, WizardStepAudience.Requester);

    private bool HasUserInputFields(ContractTemplateVersion version, WizardStepAudience audience)
        => version.Fields.Any(f =>
            f.IsActive && f.Source == TemplateFieldSource.UserInput && FieldMatchesAudience(version, f, audience));

    private bool HasFilledRequiredFields(ContractTemplateVersion version, WizardStepAudience audience)
    {
        var values = _fieldValues.ToDictionary(v => v.FieldKey, v => v.Value, StringComparer.OrdinalIgnoreCase);
        foreach (var field in version.Fields.Where(f => f.IsActive && f.Source == TemplateFieldSource.UserInput && f.Required))
        {
            if (!FieldMatchesAudience(version, field, audience))
                continue;
            values.TryGetValue(field.Key, out var value);
            if (string.IsNullOrWhiteSpace(value))
                return false;
        }

        return true;
    }

    private static bool FieldMatchesAudience(
        ContractTemplateVersion version,
        ContractTemplateField field,
        WizardStepAudience audience)
    {
        var step = version.Steps.FirstOrDefault(s => s.Id == field.StepId);
        return step is not null && step.IsActive && step.Audience == audience;
    }

    private void EnsureBoundTemplate()
    {
        if (TemplateId is null || TemplateVersionId is null)
            throw new DomainException("request.template.missing", "این درخواست به قالب متصل نیست.");
    }
}
