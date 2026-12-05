namespace ContractPlatform.Application.Features.Permissions.Dtos;

/// <param name="Code">کد رکورد.</param>
/// <param name="Name">نام رکورد.</param>
/// <param name="Module">ماژول مربوط به مجوز.</param>
public sealed record PermissionCatalogItemDto(string Code, string Name, string Module);

// A named starting point (e.g. "tenant admin"), already reduced to codes the caller may grant.
/// <param name="Key">کلید مورد برای شناسایی و ارجاع.</param>
/// <param name="Name">نام رکورد.</param>
/// <param name="Codes">فهرست کدهای مجوز.</param>
public sealed record PermissionPresetDto(string Key, string Name, IReadOnlyList<string> Codes);

/// <param name="Items">فهرست موارد بازگشتی.</param>
/// <param name="Presets">مجموعه‌های از پیش تعریف‌شدهٔ مجوزها.</param>
public sealed record PermissionCatalogDto(
    IReadOnlyList<PermissionCatalogItemDto> Items,
    IReadOnlyList<PermissionPresetDto> Presets);

/// <param name="Key">کلید مورد برای شناسایی و ارجاع.</param>
/// <param name="Title">عنوان نمایشی.</param>
/// <param name="Href">مسیر مقصد گزینهٔ منو.</param>
public sealed record MenuItemDto(string Key, string Title, string Href);

/// <param name="Key">کلید مورد برای شناسایی و ارجاع.</param>
/// <param name="Title">عنوان نمایشی.</param>
/// <param name="Items">فهرست موارد بازگشتی.</param>
public sealed record MenuGroupDto(string Key, string Title, IReadOnlyList<MenuItemDto> Items);

// What the signed-in user may see, for UI visibility only: codes, the menu built from them, the landing page.
/// <param name="Permissions">فهرست کدهای مجوز کاربر.</param>
/// <param name="Menu">گروه‌های منوی در دسترس کاربر.</param>
/// <param name="HomeHref">مسیر صفحهٔ آغازین کاربر.</param>
public sealed record MyAccessDto(
    IReadOnlyList<string> Permissions,
    IReadOnlyList<MenuGroupDto> Menu,
    string HomeHref);
