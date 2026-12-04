namespace ContractPlatform.Application.Features.Permissions.Dtos;

public sealed record PermissionCatalogItemDto(string Code, string Name, string Module);

// A named starting point (e.g. "tenant admin"), already reduced to codes the caller may grant.
public sealed record PermissionPresetDto(string Key, string Name, IReadOnlyList<string> Codes);

public sealed record PermissionCatalogDto(
    IReadOnlyList<PermissionCatalogItemDto> Items,
    IReadOnlyList<PermissionPresetDto> Presets);

public sealed record MenuItemDto(string Key, string Title, string Href);

public sealed record MenuGroupDto(string Key, string Title, IReadOnlyList<MenuItemDto> Items);

// What the signed-in user may see, for UI visibility only: codes, the menu built from them, the landing page.
public sealed record MyAccessDto(
    IReadOnlyList<string> Permissions,
    IReadOnlyList<MenuGroupDto> Menu,
    string HomeHref);
