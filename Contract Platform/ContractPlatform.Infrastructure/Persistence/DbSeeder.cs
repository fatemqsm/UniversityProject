using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Features.Tenants;
using ContractPlatform.Domain;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;
using ContractPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ContractPlatform.Infrastructure.Persistence;

public static class DbSeeder
{
    public const string DemoPassword = "Passw0rd!";

    public static async Task SeedAsync(ContractPlatformDbContext db, IPasswordHasher hasher, ILogger logger)
    {
        await EnsurePermissionsAsync(db);
        await EnsurePlatformAdminAsync(db, hasher, logger);
        await EnsureSepidTenantAsync(db);
        await EnsureTenantDefaultsAsync(db);

        if (await db.Tenants.AnyAsync(t => t.Code == TenantCodes.Radisan))
            return;

        var tenant = Tenant.Create("رادیسان", TenantCodes.Radisan);
        db.Tenants.Add(tenant);
        var types = TenantDefaults.Add(db, tenant.Id);
        await db.SaveChangesAsync();

        var healthcare = types.Single(t => t.Code == PartyTypeCodes.HealthcareCenter);
        var insurance = types.Single(t => t.Code == PartyTypeCodes.InsuranceCompany);
        var other = types.Single(t => t.Code == PartyTypeCodes.OtherOrganization);

        var hash = hasher.Hash(DemoPassword);
        var adminParty = Party.Create(tenant.Id, "مدیر رادیسان", other.Id, LegalType.LegalEntity);
        var center = Party.Create(tenant.Id, "مرکز نور", healthcare.Id, LegalType.LegalEntity, "021-11000000", nationalId: "14001234567");
        var asia = Party.Create(tenant.Id, "کارشناس بیمه آسیا", insurance.Id, LegalType.LegalEntity, "021-33000000", nationalId: "14007654322");
        var parsian = Party.Create(tenant.Id, "کارشناس بیمه پارسیان", insurance.Id, LegalType.LegalEntity, "021-44000000", nationalId: "14007654323");

        var admin = User.Create(adminParty, "admin", "admin@radisan.local", hash, "مدیر رادیسان");
        var centerUser = User.Create(center, "center", "center@noor.local", hash, "مرکز نور");
        var asiaUser = User.Create(asia, "asia", "asia@insurance.local", hash, "کارشناس بیمه آسیا");
        var parsianUser = User.Create(parsian, "parsian", "parsian@insurance.local", hash, "کارشناس بیمه پارسیان");

        // Insurance companies also manage their own templates and register parties.
        string[] insuranceCodes =
        [
            .. PermissionBundles.PartyUser.Codes,
            PermissionCatalog.TemplatesView,
            PermissionCatalog.TemplatesCreate,
            PermissionCatalog.TemplatesUpdate,
            PermissionCatalog.TemplatesPublish,
            PermissionCatalog.TemplatesArchive,
            PermissionCatalog.PartiesCreate
        ];
        admin.ReplacePermissions(await LoadPermissionsAsync(db, PermissionBundles.TenantAdmin.Codes), null);
        centerUser.ReplacePermissions(await LoadPermissionsAsync(db, PermissionBundles.PartyUser.Codes), null);
        asiaUser.ReplacePermissions(await LoadPermissionsAsync(db, insuranceCodes), null);
        parsianUser.ReplacePermissions(await LoadPermissionsAsync(db, insuranceCodes), null);

        var template = ContractTemplate.Create(
            "قالب همکاری درمان و بیمه",
            healthcare.Id,
            """
            <h1>قرارداد همکاری ارائه خدمات درمانی</h1>
            <p><strong>شماره قرارداد:</strong> {{ContractNumber}}<br/>
            <strong>نوع قرارداد:</strong> {{ContractType}}</p>
            <p><strong>طرف اول (مرکز درمانی):</strong> {{RequesterName}}<br/>
            <strong>طرف دوم (شرکت بیمه):</strong> {{TargetName}}</p>
            <h2>ماده ۱ — موضوع</h2>
            <p>موضوع این قرارداد، همکاری در ارائه خدمات درمانی تحت پوشش بیمه به بیمه‌شدگان طرف دوم است.</p>
            <h2>ماده ۲ — مدت</h2>
            <p>این قرارداد از تاریخ امضای طرفین به مدت یک سال شمسی معتبر است و در صورت توافق کتبی قابل تمدید خواهد بود.</p>
            <h2>ماده ۳ — تعهدات مرکز درمانی</h2>
            <p>مرکز درمانی موظف است خدمات را مطابق استانداردهای مورد توافق و تعرفه‌های مندرج ارائه نماید.</p>
            <h2>ماده ۴ — تعهدات شرکت بیمه</h2>
            <p>شرکت بیمه موظف است اسناد هزینه‌ای معتبر را در مهلت مقرر بررسی و تسویه کند.</p>
            <h2>ماده ۵ — محرمانگی</h2>
            <p>طرفین اطلاعات قراردادی و داده‌های بیماران را محرمانه تلقی می‌کنند.</p>
            <p><em>یادداشت درخواست:</em> {{Notes}}</p>
            """,
            asia.Id);

        db.Parties.AddRange(adminParty, center, asia, parsian);
        db.Users.AddRange(admin, centerUser, asiaUser, parsianUser);
        await db.AddTemplateGraphAsync(template);

        logger.LogInformation("Demo tenant seeded. Login with admin / {Password}", DemoPassword);
    }

    // Inserts missing codes and keeps names current; never deletes (codes are referenced by grants).
    private static async Task EnsurePermissionsAsync(ContractPlatformDbContext db)
    {
        var existing = await db.Permissions.ToListAsync();
        foreach (var definition in PermissionCatalog.All)
        {
            var row = existing.FirstOrDefault(p => p.Code.Equals(definition.Code, StringComparison.OrdinalIgnoreCase));
            if (row is null)
                db.Permissions.Add(Permission.Create(definition.Code, definition.Name));
            else
                row.Rename(definition.Name);
        }

        if (db.ChangeTracker.HasChanges())
            await db.SaveChangesAsync();
    }

    // Every platform (party-less) user holds every System permission; also the recovery path for a lost
    // grant. Only adds. A missing platform user is created with the demo password.
    private static async Task EnsurePlatformAdminAsync(ContractPlatformDbContext db, IPasswordHasher hasher, ILogger logger)
    {
        var admins = await db.Users.IgnoreQueryFilters()
            .Include(u => u.Permissions)
                .ThenInclude(p => p.Permission)
            .Where(u => u.PartyId == null)
            .ToListAsync();
        if (admins.Count == 0)
        {
            var admin = User.CreatePlatformUser("superadmin", "superadmin@radisan.local", hasher.Hash(DemoPassword), "مدیر سامانه");
            db.Users.Add(admin);
            admins.Add(admin);
            logger.LogInformation("Platform admin seeded. Login with superadmin / {Password}", DemoPassword);
        }

        foreach (var admin in admins)
        {
            var missing = PermissionBundles.PlatformAdmin.Codes.Where(c => !admin.HasPermission(c)).ToList();
            if (missing.Count == 0)
                continue;
            var held = admin.Permissions.Select(p => p.Permission).ToList();
            admin.ReplacePermissions([.. held, .. await LoadPermissionsAsync(db, missing)], null);
        }

        if (db.ChangeTracker.HasChanges())
            await db.SaveChangesAsync();
    }

    private static async Task<List<Permission>> LoadPermissionsAsync(ContractPlatformDbContext db, IReadOnlyList<string> codes)
    {
        var permissions = await db.Permissions
            .Where(p => codes.Contains(p.Code))
            .ToListAsync();
        if (permissions.Count != codes.Count)
            throw new InvalidOperationException("دسترسی مورد نظر در کاتالوگ یافت نشد.");
        return permissions;
    }

    // Defaults are given once: a tenant that already has party types keeps its own (customized) set.
    private static async Task EnsureTenantDefaultsAsync(ContractPlatformDbContext db)
    {
        var tenantIds = await db.Tenants.Select(t => t.Id).ToListAsync();
        var provisioned = await db.PartyTypes.IgnoreQueryFilters()
            .Select(t => t.TenantId)
            .Distinct()
            .ToListAsync();

        foreach (var tenantId in tenantIds.Except(provisioned))
            TenantDefaults.Add(db, tenantId);

        if (db.ChangeTracker.HasChanges())
            await db.SaveChangesAsync();
    }

    private static async Task EnsureSepidTenantAsync(ContractPlatformDbContext db)
    {
        var tenant = await db.Tenants.FirstOrDefaultAsync(t => t.Code == TenantCodes.Sepid);
        if (tenant is null)
        {
            db.Tenants.Add(Tenant.Create("سپید", TenantCodes.Sepid));
            await db.SaveChangesAsync();
            return;
        }

        tenant.Rename("سپید");
        tenant.Activate();
        if (db.ChangeTracker.HasChanges())
            await db.SaveChangesAsync();
    }

    //private static async Task ClearDemoPartyBaleTokensAsync(ContractPlatformDbContext db)
    //{
    //    var parties = await db.Parties.IgnoreQueryFilters()
    //        .Where(p => p.Email == "asia@insurance.local"
    //            || p.Email == "parsian@insurance.local"
    //            || p.Email == "center@noor.local")
    //        .ToListAsync();
    //    foreach (var party in parties)
    //    {
    //        if (party.BaleWalletId is null)
    //            continue;
    //        party.SetBaleWalletId(null);
    //    }

    //    if (db.ChangeTracker.HasChanges())
    //        await db.SaveChangesAsync();
    //}
}
