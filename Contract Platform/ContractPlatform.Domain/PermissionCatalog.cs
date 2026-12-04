namespace ContractPlatform.Domain;

// System: platform (party-less) users only. Tenant: effective inside the holder's tenant;
// party and ownership rules still apply.
public enum PermissionScope
{
    System = 1,
    Tenant = 2
}

public sealed record PermissionDefinition(string Code, string Name, string Module, PermissionScope Scope);

// The authoritative permission catalog. Codes are stable identifiers: never rename one,
// add a new code instead. DbSeeder syncs these rows into the Permissions table.
public static class PermissionCatalog
{
    public const string SystemTenantsView = "System.Tenants.View";
    public const string SystemTenantsManage = "System.Tenants.Manage";
    public const string SystemPartyTypesView = "System.PartyTypes.View";
    public const string SystemPartyTypesManage = "System.PartyTypes.Manage";
    public const string SystemContractRulesView = "System.ContractRules.View";
    public const string SystemContractRulesManage = "System.ContractRules.Manage";
    public const string SystemContractRequestsView = "System.ContractRequests.View";
    public const string SystemUsersView = "System.Users.View";
    public const string SystemUsersManage = "System.Users.Manage";
    public const string SystemContractsView = "System.Contracts.View";
    public const string SystemPartiesManage = "System.Parties.Manage";

    public const string UsersView = "Users.View";
    public const string UsersCreate = "Users.Create";
    public const string UsersUpdate = "Users.Update";
    public const string UsersManageStatus = "Users.ManageStatus";
    public const string UsersManagePermissions = "Users.ManagePermissions";

    public const string PartiesView = "Parties.View";
    public const string PartiesCreate = "Parties.Create";
    public const string PartiesUpdate = "Parties.Update";
    public const string PartyProfileManageWallet = "PartyProfile.ManageWallet";
    public const string PartyTypesView = "PartyTypes.View";

    public const string TemplatesView = "Templates.View";
    public const string TemplatesCreate = "Templates.Create";
    public const string TemplatesUpdate = "Templates.Update";
    public const string TemplatesPublish = "Templates.Publish";
    public const string TemplatesArchive = "Templates.Archive";
    public const string TemplatesManageGlobal = "Templates.ManageGlobal";

    public const string ContractRequestsView = "ContractRequests.View";
    public const string ContractRequestsViewAll = "ContractRequests.ViewAll";
    public const string ContractRequestsCreate = "ContractRequests.Create";
    public const string ContractRequestsManageContent = "ContractRequests.ManageContent";
    public const string ContractRequestsReview = "ContractRequests.Review";
    public const string ContractRequestsCollaborate = "ContractRequests.Collaborate";

    public const string ContractsView = "Contracts.View";
    public const string ContractsViewAll = "Contracts.ViewAll";
    public const string ContractsViewContent = "Contracts.ViewContent";
    public const string ContractsNegotiate = "Contracts.Negotiate";
    public const string ContractsSign = "Contracts.Sign";
    public const string ContractsCollaborate = "Contracts.Collaborate";

    public const string PaymentsView = "Payments.View";
    public const string PaymentsIssue = "Payments.Issue";
    public const string PaymentsPay = "Payments.Pay";

    public static readonly IReadOnlyList<PermissionDefinition> All =
    [
        new(SystemTenantsView, "مشاهده سازمان‌ها", "Tenants", PermissionScope.System),
        new(SystemTenantsManage, "مدیریت سازمان‌ها", "Tenants", PermissionScope.System),
        new(SystemPartyTypesView, "مشاهده نوع‌های طرف قرارداد سازمان‌ها", "PartyTypes", PermissionScope.System),
        new(SystemPartyTypesManage, "مدیریت نوع‌های طرف قرارداد سازمان‌ها", "PartyTypes", PermissionScope.System),
        new(SystemContractRulesView, "مشاهده قواعد قرارداد", "ContractRules", PermissionScope.System),
        new(SystemContractRulesManage, "مدیریت قواعد قرارداد", "ContractRules", PermissionScope.System),
        new(SystemContractRequestsView, "مشاهده درخواست‌های قرارداد همه سازمان‌ها", "ContractRequests", PermissionScope.System),
        new(SystemUsersView, "مشاهده کاربران همه سازمان‌ها", "Users", PermissionScope.System),
        new(SystemUsersManage, "مدیریت کاربران همه سازمان‌ها", "Users", PermissionScope.System),
        new(SystemContractsView, "مشاهده قراردادهای همه سازمان‌ها", "Contracts", PermissionScope.System),
        new(SystemPartiesManage, "ایجاد طرف قرارداد در همه سازمان‌ها", "Parties", PermissionScope.System),

        new(UsersView, "مشاهده کاربران", "Users", PermissionScope.Tenant),
        new(UsersCreate, "ایجاد کاربر", "Users", PermissionScope.Tenant),
        new(UsersUpdate, "ویرایش کاربر", "Users", PermissionScope.Tenant),
        new(UsersManageStatus, "فعال و غیرفعال‌سازی کاربر", "Users", PermissionScope.Tenant),
        new(UsersManagePermissions, "مدیریت دسترسی کاربران", "Users", PermissionScope.Tenant),

        new(PartiesView, "مشاهده طرف‌های قرارداد", "Parties", PermissionScope.Tenant),
        new(PartiesCreate, "ایجاد طرف قرارداد", "Parties", PermissionScope.Tenant),
        new(PartiesUpdate, "ویرایش طرف قرارداد", "Parties", PermissionScope.Tenant),
        new(PartyProfileManageWallet, "مدیریت کیف‌پول بله طرف خود", "Parties", PermissionScope.Tenant),
        new(PartyTypesView, "مشاهده همه نوع‌های طرف قرارداد", "PartyTypes", PermissionScope.Tenant),

        new(TemplatesView, "مشاهده قالب‌ها", "Templates", PermissionScope.Tenant),
        new(TemplatesCreate, "ایجاد قالب", "Templates", PermissionScope.Tenant),
        new(TemplatesUpdate, "ویرایش قالب", "Templates", PermissionScope.Tenant),
        new(TemplatesPublish, "انتشار و فعال‌سازی قالب", "Templates", PermissionScope.Tenant),
        new(TemplatesArchive, "بایگانی قالب", "Templates", PermissionScope.Tenant),
        new(TemplatesManageGlobal, "مدیریت قالب‌های سراسری", "Templates", PermissionScope.Tenant),

        new(ContractRequestsView, "مشاهده درخواست‌های قرارداد", "ContractRequests", PermissionScope.Tenant),
        new(ContractRequestsViewAll, "مشاهده همه درخواست‌های قرارداد سازمان", "ContractRequests", PermissionScope.Tenant),
        new(ContractRequestsCreate, "ایجاد و ارسال درخواست قرارداد", "ContractRequests", PermissionScope.Tenant),
        new(ContractRequestsManageContent, "تکمیل قرارداد توسط متقاضی", "ContractRequests", PermissionScope.Tenant),
        new(ContractRequestsReview, "بررسی، تأیید و رد درخواست قرارداد", "ContractRequests", PermissionScope.Tenant),
        new(ContractRequestsCollaborate, "یادداشت و پیوست درخواست قرارداد", "ContractRequests", PermissionScope.Tenant),

        new(ContractsView, "مشاهده قراردادها", "Contracts", PermissionScope.Tenant),
        new(ContractsViewAll, "مشاهده همه قراردادهای سازمان", "Contracts", PermissionScope.Tenant),
        new(ContractsViewContent, "مشاهده متن قرارداد طرف‌های دیگر", "Contracts", PermissionScope.Tenant),
        new(ContractsNegotiate, "ثبت و پذیرش نسخه قرارداد", "Contracts", PermissionScope.Tenant),
        new(ContractsSign, "امضای قرارداد", "Contracts", PermissionScope.Tenant),
        new(ContractsCollaborate, "یادداشت و پیوست قرارداد", "Contracts", PermissionScope.Tenant),

        new(PaymentsView, "مشاهده پرداخت", "Payments", PermissionScope.Tenant),
        new(PaymentsIssue, "صدور صورتحساب", "Payments", PermissionScope.Tenant),
        new(PaymentsPay, "پرداخت صورتحساب", "Payments", PermissionScope.Tenant)
    ];

    public static PermissionDefinition? Find(string code)
        => All.FirstOrDefault(p => p.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
}
