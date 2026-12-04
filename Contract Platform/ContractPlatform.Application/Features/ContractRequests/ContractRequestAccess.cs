using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Application.Features.ContractRequests.Dtos;
using ContractPlatform.Domain;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Application.Features.ContractRequests;

// Acting on a request needs membership of the side concerned plus that side's permission;
// ContractRequests.ViewAll only lets a non-member view it.
internal static class ContractRequestAccess
{
    public static bool IsRequester(ICurrentUser user, ContractRequest request)
        => user.BelongsTo(request.RequesterPartyId);

    public static bool IsRecipient(ICurrentUser user, ContractRequest request)
        => user.BelongsTo(request.TargetPartyId);

    public static bool IsContentEditor(ICurrentUser user, ContractRequest request)
        => user.BelongsTo(request.ContentEditorPartyId);

    public static void EnsureCanView(ICurrentUser user, ContractRequest request)
        => user.EnsureCanView(PermissionCatalog.ContractRequestsViewAll, request.RequesterPartyId, request.TargetPartyId);

    public static string ViewerRole(ICurrentUser user, ContractRequest request)
    {
        var requester = IsRequester(user, request);
        var recipient = IsRecipient(user, request);
        if (requester && recipient)
            return "Both";
        if (recipient)
            return nameof(WizardStepAudience.Recipient);
        return nameof(WizardStepAudience.Requester);
    }

    public static bool CanEditAudience(
        ICurrentUser user,
        ContractRequest request,
        ContractTemplateVersion? version,
        WizardStepAudience audience)
    {
        var bound = request.TemplateId is not null && request.TemplateVersionId is not null;
        var reviewable = request.Status is ContractRequestStatus.Submitted or ContractRequestStatus.UnderReview;
        var awaitingRequesterInfo = request.Status == ContractRequestStatus.AwaitingRequesterInfo;
        if (audience == WizardStepAudience.Requester)
        {
            return IsRequester(user, request)
                && user.Has(PermissionCatalog.ContractRequestsCreate)
                && bound
                && !request.RequesterInputCompleted
                && (request.Status == ContractRequestStatus.Draft || reviewable || awaitingRequesterInfo);
        }

        if (!IsRecipient(user, request) || !user.Has(PermissionCatalog.ContractRequestsReview)
            || !bound || !(reviewable || awaitingRequesterInfo))
            return false;
        if (version is null)
            return true;
        return request.RecipientUserInputStillOpen(version);
    }

    public static ContractRequestCapabilitiesDto Capabilities(
        ICurrentUser user,
        ContractRequest request,
        string? amendmentStatus,
        ContractTemplateVersion? version = null)
    {
        var requester = IsRequester(user, request);
        var recipient = IsRecipient(user, request);
        var bound = request.TemplateId is not null && request.TemplateVersionId is not null;
        // A non-member viewing through ContractRequests.ViewAll can only look.
        if (!requester && !recipient)
            return new ContractRequestCapabilitiesDto(
                ViewerRole(user, request),
                CanSelectTemplate: false,
                CanSaveDraft: false,
                CanSubmit: false,
                CanEditFields: false,
                CanCreateAmendment: false,
                CanApproveAmendment: false,
                CanReject: false,
                CanAddComment: false,
                CanViewWizard: bound);

        var editor = IsContentEditor(user, request) && HasEditorPermission(user, request);
        var canCreate = user.Has(PermissionCatalog.ContractRequestsCreate);
        var canReview = user.Has(PermissionCatalog.ContractRequestsReview);
        var canCollaborate = user.Has(PermissionCatalog.ContractRequestsCollaborate);
        var reviewable = request.Status is ContractRequestStatus.Submitted or ContractRequestStatus.UnderReview;
        var awaitingRequesterInfo = request.Status == ContractRequestStatus.AwaitingRequesterInfo;
        var partiesInputComplete = version is not null && request.BothPartiesHaveCompletedInput(version);
        var negotiable = amendmentStatus is null or "DraftGenerated" or "Negotiation";
        var canSelectTemplate = editor && reviewable && !bound;
        var open = request.Status is not (ContractRequestStatus.Approved or ContractRequestStatus.Rejected or ContractRequestStatus.Cancelled);
        var canEditContractDates = editor && bound && open;
        var canSetRequiresPayment = false;
        var canSetPaymentResponsibility = false;
        var canEditFields = CanEditAudience(user, request, version, WizardStepAudience.Requester)
            || CanEditAudience(user, request, version, WizardStepAudience.Recipient);
        var canSaveDraft = canEditFields || canEditContractDates;
        var canViewWizard = canSelectTemplate || (bound && (requester || recipient));
        var datesReady = !string.IsNullOrWhiteSpace(request.StartDate) && !string.IsNullOrWhiteSpace(request.EndDate);
        var canEditContractBody = editor && reviewable && bound && partiesInputComplete && negotiable;
        var canCreateAmendment = canEditContractBody && datesReady;
        var canApproveAmendment = recipient && canReview && reviewable && bound && partiesInputComplete && datesReady;
        var canCancel = requester && canCreate && open && request.Status is ContractRequestStatus.Submitted
            or ContractRequestStatus.UnderReview or ContractRequestStatus.AwaitingRequesterInfo;

        return new ContractRequestCapabilitiesDto(
            ViewerRole(user, request),
            canSelectTemplate,
            canSaveDraft,
            requester && canCreate && request.Status == ContractRequestStatus.Draft && bound && !request.RequesterInputCompleted,
            canEditFields,
            canCreateAmendment,
            canApproveAmendment,
            recipient && canReview && (reviewable || awaitingRequesterInfo),
            canCollaborate && open && (requester || recipient) && !(requester && request.Status == ContractRequestStatus.Draft),
            canViewWizard,
            canCancel,
            canSetRequiresPayment,
            canSetPaymentResponsibility,
            canEditContractBody,
            canEditContractDates);
    }

    public static bool CanEditContractDates(ICurrentUser user, ContractRequest request)
    {
        var bound = request.TemplateId is not null && request.TemplateVersionId is not null;
        var open = request.Status is not (ContractRequestStatus.Approved or ContractRequestStatus.Rejected or ContractRequestStatus.Cancelled);
        return IsContentEditor(user, request) && HasEditorPermission(user, request) && bound && open;
    }

    // The editor side's permission: the requester edits under ManageContent, the target under Review.
    public static bool HasEditorPermission(ICurrentUser user, ContractRequest request)
        => user.Has(request.RequesterManagesContract
            ? PermissionCatalog.ContractRequestsManageContent
            : PermissionCatalog.ContractRequestsReview);

    public static void EnsureEditor(ICurrentUser user, ContractRequest request, string message)
    {
        if (!IsContentEditor(user, request) || !HasEditorPermission(user, request))
            throw new ForbiddenException(message);
    }
}
