using System.Reflection;
using ContractPlatform.Application.Features.Auth;
using ContractPlatform.Application.Features.ContractRequests;
using ContractPlatform.Application.Features.ContractRequests.Commands.AddContractRequestAttachment;
using ContractPlatform.Application.Features.ContractRequests.Commands.AddContractRequestComment;
using ContractPlatform.Application.Features.ContractRequests.Commands.ApproveContractRequestAmendment;
using ContractPlatform.Application.Features.ContractRequests.Commands.CancelContractRequest;
using ContractPlatform.Application.Features.ContractRequests.Commands.CompleteContractRequestReview;
using ContractPlatform.Application.Features.ContractRequests.Commands.CreateContractRequestAmendment;
using ContractPlatform.Application.Features.ContractRequests.Commands.DeleteContractRequestAttachment;
using ContractPlatform.Application.Features.ContractRequests.Commands.SaveContractRequestDraft;
using ContractPlatform.Application.Features.ContractRequests.Commands.SelectContractRequestTemplate;
using ContractPlatform.Application.Features.ContractRequests.Commands.SubmitContractRequest;
using ContractPlatform.Application.Features.ContractRequests.Queries.GetAdminContractRequestById;
using ContractPlatform.Application.Features.ContractRequests.Queries.GetContractRequestAttachment;
using ContractPlatform.Application.Features.ContractRequests.Queries.GetContractRequestAudit;
using ContractPlatform.Application.Features.ContractRequests.Queries.GetContractRequestNegotiation;
using ContractPlatform.Application.Features.ContractRequests.Queries.GetContractRequestWizard;
using ContractPlatform.Application.Features.ContractRequests.Queries.SearchAdminContractRequests;
using ContractPlatform.Application.Features.ContractRequests.Queries.SearchContractRequests;
using ContractPlatform.Application.Features.Contracts;
using ContractPlatform.Application.Features.Contracts.Commands.AddContractAttachment;
using ContractPlatform.Application.Features.Contracts.Commands.AddContractComment;
using ContractPlatform.Application.Features.Contracts.Queries.GetAdminContractById;
using ContractPlatform.Application.Features.Contracts.Queries.GetContractAttachment;
using ContractPlatform.Application.Features.Contracts.Queries.GetContractCollaboration;
using ContractPlatform.Application.Features.Contracts.Queries.SearchAdminContracts;
using ContractPlatform.Application.Features.Contracts.Queries.SearchContracts;
using ContractPlatform.Application.Features.ContractTemplates.Commands.ActivateContractTemplate;
using ContractPlatform.Application.Features.ContractTemplates.Commands.ArchiveContractTemplate;
using ContractPlatform.Application.Features.ContractTemplates.Commands.CloneContractTemplate;
using ContractPlatform.Application.Features.ContractTemplates.Commands.CreateContractTemplate;
using ContractPlatform.Application.Features.ContractTemplates.Commands.PreviewContractTemplate;
using ContractPlatform.Application.Features.ContractTemplates.Commands.PublishContractTemplate;
using ContractPlatform.Application.Features.ContractTemplates.Commands.UpdateContractTemplateDraft;
using ContractPlatform.Application.Features.ContractTemplates.Queries.GetApplicableTemplates;
using ContractPlatform.Application.Features.ContractTemplates.Queries.GetContractTemplateById;
using ContractPlatform.Application.Features.ContractTemplates.Queries.GetContractTemplateVersionById;
using ContractPlatform.Application.Features.ContractTemplates.Queries.GetContractTemplateVersions;
using ContractPlatform.Application.Features.ContractTemplates.Queries.GetKnownTemplateFields;
using ContractPlatform.Application.Features.ContractTemplates.Queries.SearchContractTemplates;
using ContractPlatform.Application.Features.Dashboard;
using ContractPlatform.Application.Features.Parties;
using ContractPlatform.Application.Features.Parties.Commands.RegisterPartyBaleWallet;
using ContractPlatform.Application.Features.Parties.Commands.UpdateParty;
using ContractPlatform.Application.Features.Parties.Queries.GetCurrentParty;
using ContractPlatform.Application.Features.Parties.Queries.LookupParties;
using ContractPlatform.Application.Features.Parties.Queries.LookupTenantParties;
using ContractPlatform.Application.Features.Parties.Queries.SearchParties;
using ContractPlatform.Application.Features.Parties.Queries.SearchTenantParties;
using ContractPlatform.Application.Features.PartyTypeContractRules.Commands.CreatePartyTypeContractRule;
using ContractPlatform.Application.Features.PartyTypeContractRules.Commands.DeletePartyTypeContractRule;
using ContractPlatform.Application.Features.PartyTypeContractRules.Queries.SearchPartyTypeContractRules;
using ContractPlatform.Application.Features.PartyTypes.Commands.ActivatePartyType;
using ContractPlatform.Application.Features.PartyTypes.Commands.CreatePartyType;
using ContractPlatform.Application.Features.PartyTypes.Commands.DeactivatePartyType;
using ContractPlatform.Application.Features.PartyTypes.Commands.UpdatePartyType;
using ContractPlatform.Application.Features.PartyTypes.Queries.GetAllPartyTypes;
using ContractPlatform.Application.Features.PartyTypes.Queries.GetPartyTypes;
using ContractPlatform.Application.Features.PartyTypes.Queries.LookupPartyTypeCatalog;
using ContractPlatform.Application.Features.PartyTypes.Queries.SearchPartyTypeCatalog;
using ContractPlatform.Application.Features.Payments.Commands.CreateContractPayment;
using ContractPlatform.Application.Features.Payments.Commands.HandleBaleWebhook;
using ContractPlatform.Application.Features.Payments.Commands.InquireContractPayment;
using ContractPlatform.Application.Features.Payments.Commands.RegisterPayerBaleWallet;
using ContractPlatform.Application.Features.Payments.Queries.GetContractPayment;
using ContractPlatform.Application.Features.Permissions.Queries.GetMyPermissions;
using ContractPlatform.Application.Features.Permissions.Queries.GetPermissionCatalog;
using ContractPlatform.Application.Features.Tenants.Commands.ActivateTenant;
using ContractPlatform.Application.Features.Tenants.Commands.CreateTenant;
using ContractPlatform.Application.Features.Tenants.Commands.DeactivateTenant;
using ContractPlatform.Application.Features.Tenants.Commands.UpdateTenant;
using ContractPlatform.Application.Features.Tenants.Queries.LookupTenants;
using ContractPlatform.Application.Features.Tenants.Queries.SearchTenants;
using ContractPlatform.Application.Features.Users.Commands.ActivateUser;
using ContractPlatform.Application.Features.Users.Commands.CreateUser;
using ContractPlatform.Application.Features.Users.Commands.DeactivateUser;
using ContractPlatform.Application.Features.Users.Commands.UpdateUser;
using ContractPlatform.Application.Features.Users.Commands.UpdateUserPermissions;
using ContractPlatform.Application.Features.Users.Queries.GetUser;
using ContractPlatform.Application.Features.Users.Queries.SearchTenantUsers;
using ContractPlatform.Domain;
using MediatR;
using P = ContractPlatform.Domain.PermissionCatalog;

namespace ContractPlatform.Application.Common;

public enum RequestAccess
{
    // No signed-in user needed (login, SSO).
    Anonymous = 1,
    // Sent by the platform itself (Bale webhook and poller); no user permission applies.
    System = 2,
    // Any signed-in, active user; data is still scoped by the handler.
    Authenticated = 3,
    // Every listed permission.
    AllOf = 4,
    // At least one listed permission (the handler then decides which side or scope applies).
    AnyOf = 5
}

public sealed record RequestRequirement(RequestAccess Access, IReadOnlyList<string> Codes)
{
    public bool IsSatisfiedBy(Func<string, bool> has) => Access switch
    {
        RequestAccess.AllOf => Codes.All(has),
        RequestAccess.AnyOf => Codes.Any(has),
        _ => true
    };
}

// The single authorization matrix: every MediatR request declares what it needs.
// PermissionBehavior evaluates it; handlers keep party, ownership and tenant checks.
// A request type missing from this table fails application startup (EnsureComplete).
public static class RequestPermissions
{
    private static RequestRequirement Anonymous => new(RequestAccess.Anonymous, []);
    private static RequestRequirement SystemRequest => new(RequestAccess.System, []);
    private static RequestRequirement Authenticated => new(RequestAccess.Authenticated, []);
    private static RequestRequirement All(params string[] codes) => new(RequestAccess.AllOf, codes);
    private static RequestRequirement Any(params string[] codes) => new(RequestAccess.AnyOf, codes);

    // ViewAll implies View: the handler then shows the tenant's records instead of the party's own.
    private static RequestRequirement ViewRequests => Any(P.ContractRequestsView, P.ContractRequestsViewAll);
    private static RequestRequirement ViewContracts => Any(P.ContractsView, P.ContractsViewAll);

    private static readonly IReadOnlyDictionary<Type, RequestRequirement> Map = new Dictionary<Type, RequestRequirement>
    {
        // Auth
        [typeof(LoginCommand)] = Anonymous,
        [typeof(SsoLoginCommand)] = Anonymous,
        [typeof(SsoCompleteCommand)] = Authenticated,
        [typeof(GetMyPermissionsQuery)] = Authenticated,
        // Everyone who grants permissions: user admins and party creators (the party's first user).
        [typeof(GetPermissionCatalogQuery)] = Any(
            P.UsersCreate, P.UsersManagePermissions, P.PartiesCreate, P.SystemUsersManage, P.SystemPartiesManage),

        // Tenants (platform)
        [typeof(SearchTenantsQuery)] = All(P.SystemTenantsView),
        [typeof(LookupTenantsQuery)] = All(P.SystemTenantsView),
        [typeof(CreateTenantCommand)] = All(P.SystemTenantsManage),
        [typeof(UpdateTenantCommand)] = All(P.SystemTenantsManage),
        [typeof(ActivateTenantCommand)] = All(P.SystemTenantsManage),
        [typeof(DeactivateTenantCommand)] = All(P.SystemTenantsManage),

        // Party types
        [typeof(GetPartyTypesQuery)] = Authenticated,
        [typeof(GetAllPartyTypesQuery)] = All(P.PartyTypesView),
        [typeof(SearchPartyTypeCatalogQuery)] = All(P.SystemPartyTypesView),
        // Also the party-type picker of the user-admin screens (own tenant).
        [typeof(LookupPartyTypeCatalogQuery)] = Any(P.SystemPartyTypesView, P.UsersCreate, P.UsersUpdate),
        [typeof(CreatePartyTypeCommand)] = All(P.SystemPartyTypesManage),
        [typeof(UpdatePartyTypeCommand)] = All(P.SystemPartyTypesManage),
        [typeof(ActivatePartyTypeCommand)] = All(P.SystemPartyTypesManage),
        [typeof(DeactivatePartyTypeCommand)] = All(P.SystemPartyTypesManage),

        // Party-type contract rules
        [typeof(SearchPartyTypeContractRulesQuery)] = All(P.SystemContractRulesView),
        [typeof(CreatePartyTypeContractRuleCommand)] = All(P.SystemContractRulesManage),
        [typeof(DeletePartyTypeContractRuleCommand)] = All(P.SystemContractRulesManage),

        // Users
        [typeof(SearchTenantUsersQuery)] = Any(P.UsersView, P.SystemUsersView),
        [typeof(GetUserQuery)] = Any(P.UsersView, P.SystemUsersView),
        [typeof(CreateUserCommand)] = Any(P.UsersCreate, P.SystemUsersManage),
        [typeof(UpdateUserCommand)] = Any(P.UsersUpdate, P.SystemUsersManage),
        [typeof(ActivateUserCommand)] = Any(P.UsersManageStatus, P.SystemUsersManage),
        [typeof(DeactivateUserCommand)] = Any(P.UsersManageStatus, P.SystemUsersManage),
        [typeof(UpdateUserPermissionsCommand)] = Any(P.UsersManagePermissions, P.SystemUsersManage),

        // Parties
        [typeof(SearchPartiesQuery)] = All(P.PartiesView),
        // Parties of one tenant, for the platform parties screen.
        [typeof(SearchTenantPartiesQuery)] = All(P.SystemPartiesManage),
        [typeof(LookupPartiesQuery)] = All(P.PartiesView),
        // Parties of the tenant chosen on the user-creation form.
        [typeof(LookupTenantPartiesQuery)] = Any(P.UsersCreate, P.SystemUsersManage),
        [typeof(GetCurrentPartyQuery)] = Authenticated,
        // Own tenant with Parties.Create; any tenant (admin route) with System.Parties.Manage.
        [typeof(CreatePartyCommand)] = Any(P.PartiesCreate, P.SystemPartiesManage),
        // A platform admin edits a user's party from the user-admin screen.
        [typeof(UpdatePartyCommand)] = Any(P.PartiesUpdate, P.SystemUsersManage, P.SystemPartiesManage),
        [typeof(RegisterPartyBaleWalletCommand)] = All(P.PartyProfileManageWallet),

        // Dashboard (data scoped by party or ViewAll in the handler)
        [typeof(GetDashboardQuery)] = Authenticated,

        // Templates
        [typeof(SearchContractTemplatesQuery)] = All(P.TemplatesView),
        [typeof(GetContractTemplateByIdQuery)] = All(P.TemplatesView),
        [typeof(GetContractTemplateVersionsQuery)] = All(P.TemplatesView),
        [typeof(GetContractTemplateVersionByIdQuery)] = All(P.TemplatesView),
        [typeof(GetKnownTemplateFieldsQuery)] = All(P.TemplatesView),
        [typeof(PreviewContractTemplateCommand)] = All(P.TemplatesView),
        [typeof(CreateContractTemplateCommand)] = All(P.TemplatesCreate),
        [typeof(CloneContractTemplateCommand)] = All(P.TemplatesCreate),
        [typeof(UpdateContractTemplateDraftCommand)] = All(P.TemplatesUpdate),
        [typeof(PublishContractTemplateCommand)] = All(P.TemplatesPublish),
        [typeof(ActivateContractTemplateCommand)] = All(P.TemplatesPublish),
        [typeof(ArchiveContractTemplateCommand)] = All(P.TemplatesArchive),
        // Template picker of the request flow.
        [typeof(GetApplicableTemplatesQuery)] = Any(P.ContractRequestsCreate, P.ContractRequestsReview),

        // Contract requests
        [typeof(SearchContractRequestsQuery)] = ViewRequests,
        [typeof(GetContractRequestByIdQuery)] = ViewRequests,
        [typeof(GetContractRequestWizardQuery)] = ViewRequests,
        [typeof(GetContractRequestNegotiationQuery)] = ViewRequests,
        [typeof(GetContractRequestAuditQuery)] = ViewRequests,
        [typeof(GetContractRequestAttachmentQuery)] = ViewRequests,
        [typeof(CreateContractRequestCommand)] = All(P.ContractRequestsCreate),
        [typeof(SubmitContractRequestCommand)] = All(P.ContractRequestsCreate),
        [typeof(CancelContractRequestCommand)] = All(P.ContractRequestsCreate),
        // Requester and recipient both save drafts; the handler decides the side.
        [typeof(SaveContractRequestDraftCommand)] = Any(P.ContractRequestsCreate, P.ContractRequestsReview),
        // Content-editor actions: Review on the target side, ManageContent when the requester manages
        // the contract; ContractRequestAccess.EnsureEditor picks the side.
        [typeof(SelectContractRequestTemplateCommand)] = Any(P.ContractRequestsReview, P.ContractRequestsManageContent),
        [typeof(CreateContractRequestAmendmentCommand)] = Any(P.ContractRequestsReview, P.ContractRequestsManageContent),
        [typeof(CompleteContractRequestReviewCommand)] = All(P.ContractRequestsReview),
        [typeof(ApproveContractRequestAmendmentCommand)] = All(P.ContractRequestsReview),
        [typeof(ApproveContractRequestCommand)] = All(P.ContractRequestsReview),
        [typeof(RejectContractRequestCommand)] = All(P.ContractRequestsReview),
        [typeof(AddContractRequestCommentCommand)] = All(P.ContractRequestsCollaborate),
        [typeof(AddContractRequestAttachmentCommand)] = All(P.ContractRequestsCollaborate),
        [typeof(DeleteContractRequestAttachmentCommand)] = All(P.ContractRequestsCollaborate),
        [typeof(SearchAdminContractRequestsQuery)] = All(P.SystemContractRequestsView),
        [typeof(GetAdminContractRequestByIdQuery)] = All(P.SystemContractRequestsView),

        // Contracts
        [typeof(SearchContractsQuery)] = ViewContracts,
        [typeof(GetContractByIdQuery)] = ViewContracts,
        [typeof(GetContractAuditQuery)] = ViewContracts,
        [typeof(GetContractCollaborationQuery)] = ViewContracts,
        [typeof(GetContractAttachmentQuery)] = ViewContracts,
        [typeof(CreateContractVersionCommand)] = All(P.ContractsNegotiate),
        [typeof(AcceptContractVersionCommand)] = All(P.ContractsNegotiate),
        [typeof(RequestSignatureOtpCommand)] = All(P.ContractsSign),
        [typeof(SignContractCommand)] = All(P.ContractsSign),
        [typeof(AddContractCommentCommand)] = All(P.ContractsCollaborate),
        [typeof(AddContractAttachmentCommand)] = All(P.ContractsCollaborate),
        [typeof(SearchAdminContractsQuery)] = All(P.SystemContractsView),
        [typeof(GetAdminContractByIdQuery)] = All(P.SystemContractsView),

        // Payments
        [typeof(GetContractPaymentQuery)] = All(P.PaymentsView),
        [typeof(CreateContractPaymentCommand)] = All(P.PaymentsIssue),
        [typeof(RegisterPayerBaleWalletCommand)] = All(P.PaymentsPay),
        // Payer and payee both inquire.
        [typeof(InquireContractPaymentCommand)] = Any(P.PaymentsPay, P.PaymentsIssue),
        [typeof(HandleBaleWebhookCommand)] = SystemRequest
    };

    public static RequestRequirement? For(Type requestType)
        => Map.TryGetValue(requestType, out var requirement) ? requirement : null;

    // Fails startup when a request type is missing, an entry is stale, or a code is not in the catalog.
    public static void EnsureComplete(Assembly assembly)
    {
        var requestTypes = assembly.GetTypes()
            .Where(t => t is { IsAbstract: false, IsInterface: false } && IsRequest(t))
            .ToHashSet();

        var problems = new List<string>();
        problems.AddRange(requestTypes.Where(t => !Map.ContainsKey(t))
            .Select(t => $"request '{t.FullName}' has no entry"));
        problems.AddRange(Map.Keys.Where(t => !requestTypes.Contains(t))
            .Select(t => $"entry '{t.FullName}' is not a request in this assembly"));
        foreach (var (type, requirement) in Map)
        {
            if (requirement.Access is RequestAccess.AllOf or RequestAccess.AnyOf && requirement.Codes.Count == 0)
                problems.Add($"'{type.Name}' lists no permission");
            problems.AddRange(requirement.Codes.Where(c => PermissionCatalog.Find(c) is null)
                .Select(c => $"'{type.Name}' uses unknown permission '{c}'"));
        }

        if (problems.Count > 0)
            throw new InvalidOperationException(
                "RequestPermissions is incomplete: " + string.Join("; ", problems.OrderBy(p => p, StringComparer.Ordinal)));
    }

    private static bool IsRequest(Type type)
        => typeof(IBaseRequest).IsAssignableFrom(type);
}
