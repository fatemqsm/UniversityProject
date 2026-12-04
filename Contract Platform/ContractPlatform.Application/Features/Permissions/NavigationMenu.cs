using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Features.Permissions.Dtos;
using P = ContractPlatform.Domain.PermissionCatalog;

namespace ContractPlatform.Application.Features.Permissions;

// The dashboard menu, built from the caller's permissions. Display only: every page's API calls are
// checked again. An item with no permissions is shown to every user of that kind.
internal static class NavigationMenu
{
    private sealed record Item(string Key, string Title, string Href, params string[] AnyOf);

    private sealed record Group(string Key, string Title, bool Platform, params Item[] Items);

    private static readonly Group[] Groups =
    [
        new("main", "اصلی", false,
            new Item("dashboard", "داشبورد", "/dashboard"),
            new Item("request-new", "درخواست جدید", "/requests/new", P.ContractRequestsCreate),
            new Item("requests", "درخواست‌ها", "/requests", P.ContractRequestsView, P.ContractRequestsViewAll),
            new Item("contracts", "قراردادها", "/contracts", P.ContractsView, P.ContractsViewAll)),
        new("setup", "پیکربندی", false,
            new Item("templates", "قالب قرارداد", "/templates", P.TemplatesView),
            new Item("parties", "طرف‌های قرارداد", "/parties", P.PartiesCreate)),
        new("tenant-admin", "مدیریت Tenant", false,
            new Item("users", "کاربران", "/admin/users", P.UsersView)),
        new("platform-admin", "مدیریت سامانه", true,
            new Item("users", "کاربران", "/admin/users", P.SystemUsersView),
            new Item("tenants", "Tenantها", "/admin/tenants", P.SystemTenantsView),
            new Item("admin-parties", "طرف‌های قرارداد", "/admin/parties", P.SystemPartiesManage),
            new Item("party-types", "انواع طرف قرارداد", "/admin/party-types", P.SystemPartyTypesView),
            new Item("rules", "قوانین قرارداد", "/admin/rules", P.SystemContractRulesView),
            new Item("admin-requests", "درخواست‌ها", "/admin/requests", P.SystemContractRequestsView),
            new Item("admin-contracts", "قراردادها", "/admin/contracts", P.SystemContractsView))
    ];

    public static IReadOnlyList<MenuGroupDto> For(ICurrentUser user)
    {
        var platform = user.PartyId is null;
        return Groups
            .Where(g => g.Platform == platform)
            .Select(g => new MenuGroupDto(
                g.Key,
                g.Title,
                g.Items
                    .Where(i => i.AnyOf.Length == 0 || i.AnyOf.Any(user.Has))
                    .Select(i => new MenuItemDto(i.Key, i.Title, i.Href))
                    .ToList()))
            .Where(g => g.Items.Count > 0)
            .ToList();
    }

    // Where the app lands: the first menu entry (a platform user has no dashboard).
    public static string HomeHref(IReadOnlyList<MenuGroupDto> menu, ICurrentUser user)
        => user.PartyId is null
            ? menu.SelectMany(g => g.Items).Select(i => i.Href).FirstOrDefault() ?? "/profile"
            : "/dashboard";
}
