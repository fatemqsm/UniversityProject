namespace ContractPlatform.Domain;

public sealed record PermissionBundle(string Key, string Name, IReadOnlyList<string> Codes);

// Named starting points for granting permissions. A bundle grants nothing by itself: the server
// applies the usual delegation rules to whatever codes are sent.
public static class PermissionBundles
{
    public static readonly PermissionBundle PlatformAdmin = new(
        "PlatformAdmin",
        "مدیر سامانه",
        PermissionCatalog.All.Where(p => p.Scope == PermissionScope.System).Select(p => p.Code).ToList());

    public static readonly PermissionBundle TenantAdmin = new(
        "TenantAdmin",
        "مدیر سازمان",
        [
            PermissionCatalog.UsersView,
            PermissionCatalog.UsersCreate,
            PermissionCatalog.UsersUpdate,
            PermissionCatalog.UsersManageStatus,
            PermissionCatalog.UsersManagePermissions,
            PermissionCatalog.PartiesView,
            PermissionCatalog.PartiesUpdate,
            PermissionCatalog.PartyTypesView,
            PermissionCatalog.ContractRequestsView,
            PermissionCatalog.ContractRequestsViewAll,
            PermissionCatalog.ContractsView,
            PermissionCatalog.ContractsViewAll,
            PermissionCatalog.ContractsViewContent,
            PermissionCatalog.PaymentsView,
            PermissionCatalog.TemplatesView,
            PermissionCatalog.TemplatesCreate,
            PermissionCatalog.TemplatesUpdate,
            PermissionCatalog.TemplatesPublish,
            PermissionCatalog.TemplatesArchive,
            PermissionCatalog.TemplatesManageGlobal
        ]);

    // A contract party's everyday work; also what SSO sign-up grants.
    public static readonly PermissionBundle PartyUser = new(
        "PartyUser",
        "کاربر طرف قرارداد",
        [
            PermissionCatalog.PartiesView,
            PermissionCatalog.PartyProfileManageWallet,
            PermissionCatalog.ContractRequestsView,
            PermissionCatalog.ContractRequestsCreate,
            PermissionCatalog.ContractRequestsReview,
            PermissionCatalog.ContractRequestsCollaborate,
            PermissionCatalog.ContractsView,
            PermissionCatalog.ContractsNegotiate,
            PermissionCatalog.ContractsSign,
            PermissionCatalog.ContractsCollaborate,
            PermissionCatalog.PaymentsView,
            PermissionCatalog.PaymentsIssue,
            PermissionCatalog.PaymentsPay
        ]);

    public static readonly IReadOnlyList<PermissionBundle> All = [PlatformAdmin, TenantAdmin, PartyUser];
}
