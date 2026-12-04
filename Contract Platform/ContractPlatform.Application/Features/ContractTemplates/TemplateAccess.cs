using ContractPlatform.Application.Abstractions;
using ContractPlatform.Application.Common;
using ContractPlatform.Domain;
using ContractPlatform.Domain.Entities;
using ContractPlatform.Domain.Enums;

namespace ContractPlatform.Application.Features.ContractTemplates;

// Record-level template rules; RequestPermissions already required the Templates.* permission.
// An Organization template belongs to its owner party. A Global template is visible to the whole tenant
// and is managed by its owner party's users who also hold Templates.ManageGlobal.
internal static class TemplateAccess
{
    public static bool CanView(ICurrentUser user, ContractTemplate template)
        => template.Scope == TemplateScope.Global || user.BelongsTo(template.OwnerPartyId);

    public static bool CanEdit(ICurrentUser user, ContractTemplate template)
        => user.BelongsTo(template.OwnerPartyId)
           && (template.Scope != TemplateScope.Global || user.Has(PermissionCatalog.TemplatesManageGlobal));

    public static void EnsureCanView(ICurrentUser user, ContractTemplate template)
    {
        if (!CanView(user, template))
            throw new ForbiddenException("به این قالب دسترسی ندارید.");
    }

    public static void EnsureCanEdit(ICurrentUser user, ContractTemplate template)
    {
        if (!CanEdit(user, template))
            throw new ForbiddenException("فقط کاربران طرف مالک قالب (و برای قالب سراسری، دارنده دسترسی قالب‌های سراسری) می‌توانند آن را مدیریت کنند.");
    }

    public static List<(string Title, int DisplayOrder, WizardStepAudience Audience)> MapSteps(IReadOnlyList<Dtos.TemplateStepInput> steps)
        => steps
            .Select((s, i) => (
                s.Title,
                s.DisplayOrder == 0 ? i + 1 : s.DisplayOrder,
                Enum.IsDefined(s.Audience) && s.Audience != 0 ? s.Audience : WizardStepAudience.Requester))
            .ToList();

    public static List<TemplateFieldDraft> MapFields(IReadOnlyList<Dtos.TemplateFieldInput> fields)
        => fields.Select(f => new TemplateFieldDraft(
            f.StepDisplayOrder,
            f.Key,
            f.Label,
            f.FieldType,
            f.Source,
            f.Required,
            f.Editable,
            f.DefaultValue,
            f.Placeholder,
            f.DisplayOrder,
            f.ValidationJson,
            f.OptionsJson)).ToList();
}
